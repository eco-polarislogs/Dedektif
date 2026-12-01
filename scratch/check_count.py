import os
import psycopg2

conn = psycopg2.connect(host='localhost', port=5432, user='postgres', password=os.environ['DEDEKTIF_PG_PASSWORD'], dbname='dedektiflik_rpg')
cur = conn.cursor()
cur.execute('SELECT count(*) FROM "NPCDialogues"')
print('POSTGRES_COUNT:' + str(cur.fetchone()[0]))
conn.close()
