"""Veritabanında bozuk kaydedilmiş Türkçe harfleri bulur ve (istenirse) onarır.

Bozulma: UTF-8 "Ş" (C5 9E) bir ara Windows-1252/1254 ile okunup yeniden kaydedildiği için
"Åž" ya da "Å" + görünmez U+009E olarak saklanmış. (Kaynak dosya Data/schema_golge_sehir.sql
düzeltildi; ama PostgreSQL'de satırlar yalnızca ilk açılışta eklendiğinden eski kayıtlar bozuk kalır.)

Bağlantı bilgisi appsettings.json'dan okunur ve hiçbir yere yazdırılmaz.

Kullanım:
    python scratch/fix_db_turkish_encoding.py            # yalnızca tarar, hiçbir şeyi değiştirmez
    python scratch/fix_db_turkish_encoding.py --apply    # tek bir transaction içinde onarır

Önce yedek alın:  pg_dump -Fc -f yedek.dump <veritabanı>
"""
import json
import re
import sys
from pathlib import Path

import psycopg2
from psycopg2 import sql

ROOT = Path(__file__).resolve().parent.parent

# Yalnızca kesin bozulma kalıpları (Türkçe metinde meşru olarak geçmezler)
FIXES = [("Å\u009e", "Ş"), ("Åž", "Ş"), ("Å\u009f", "ş"), ("ÅŸ", "ş")]
BAD = re.compile("Å|Ã|â€|ğŸ|[\u0080-\u009f]")


def connect():
    cfg = json.loads((ROOT / "appsettings.json").read_text(encoding="utf-8-sig"))
    parts = dict(kv.split("=", 1) for kv in cfg["PostgresConnectionString"].split(";") if "=" in kv)
    return psycopg2.connect(host=parts.get("Host"), port=parts.get("Port", "5432"), dbname=parts.get("Database"),
                            user=parts.get("Username"), password=parts.get("Password"))


def repair(text):
    for a, b in FIXES:
        text = text.replace(a, b)
    return text


def main():
    apply = "--apply" in sys.argv
    conn = connect()
    conn.autocommit = False
    cur = conn.cursor()
    cur.execute("""SELECT c.table_name, c.column_name FROM information_schema.columns c
                   JOIN information_schema.tables t ON t.table_name = c.table_name AND t.table_schema = c.table_schema
                   WHERE c.table_schema = 'public' AND t.table_type = 'BASE TABLE'
                     AND c.data_type IN ('text', 'character varying', 'character')
                   ORDER BY c.table_name, c.column_name""")
    columns = cur.fetchall()

    plan, unfixable = [], []
    for table, column in columns:
        q = sql.SQL("SELECT ctid::text, {c} FROM {t} WHERE {c} ~ %s").format(c=sql.Identifier(column), t=sql.Identifier(table))
        cur.execute(q, ["Å|Ã|â€|ğŸ|[\u0080-\u009f]"])
        for ctid, value in cur.fetchall():
            fixed = repair(value)
            if BAD.search(fixed):
                unfixable.append((table, column, value[:100]))
            if fixed != value:
                plan.append((table, column, ctid, value, fixed))

    by_col = {}
    for t, c, *_ in plan:
        by_col[(t, c)] = by_col.get((t, c), 0) + 1
    print(f"Taranan metin sütunu: {len(columns)}")
    print(f"Onarılacak hücre: {len(plan)}")
    for (t, c), n in sorted(by_col.items()):
        print(f"  {t}.{c}: {n}")
    for t, c, _, before, after in plan[:6]:
        print(f"  örnek {t}.{c}: {before[:70]!r} -> {after[:70]!r}")
    if unfixable:
        print(f"Otomatik onarılamayan (dokunulmayacak) hücre: {len(unfixable)}")
        for u in unfixable[:10]:
            print("  ", u)

    if not apply:
        print("\nKURU ÇALIŞMA: hiçbir şey değiştirilmedi. Onarmak için --apply ekleyin.")
        conn.rollback()
        return

    # Aynı satırdaki tüm bozuk sütunlar tek UPDATE ile yazılır: PostgreSQL her UPDATE'te satıra yeni
    # bir ctid verdiğinden, aynı satıra ikinci kez eski ctid ile gidilemez.
    rows = {}
    for table, column, ctid, before, after in plan:
        rows.setdefault((table, ctid), []).append((column, before, after))
    try:
        for (table, ctid), cols in rows.items():
            sets = sql.SQL(", ").join(sql.SQL("{c} = %s").format(c=sql.Identifier(c)) for c, _, _ in cols)
            conds = sql.SQL(" AND ").join(sql.SQL("{c} = %s").format(c=sql.Identifier(c)) for c, _, _ in cols)
            q = sql.SQL("UPDATE {t} SET {s} WHERE ctid = %s::tid AND {w}").format(t=sql.Identifier(table), s=sets, w=conds)
            cur.execute(q, [a for _, _, a in cols] + [ctid] + [b for _, b, _ in cols])
            if cur.rowcount != 1:
                raise RuntimeError(f"{table} ({ctid}) beklenmeyen satır sayısı: {cur.rowcount}")
        # doğrulama: onarılabilir kalıp kalmamalı
        left = 0
        for table, column in {(t, c) for t, c, *_ in plan}:
            q = sql.SQL("SELECT count(*) FROM {t} WHERE {c} ~ %s").format(t=sql.Identifier(table), c=sql.Identifier(column))
            cur.execute(q, ["Å"])
            left += cur.fetchone()[0]
        if left:
            raise RuntimeError(f"Onarımdan sonra hâlâ {left} bozuk hücre var")
        conn.commit()
        print(f"\nTAMAM: {len(plan)} hücre onarıldı ve kaydedildi.")
    except Exception as e:
        conn.rollback()
        print(f"\nHATA, hiçbir değişiklik kaydedilmedi (geri alındı): {e}")
        sys.exit(1)
    finally:
        conn.close()


if __name__ == "__main__":
    main()
