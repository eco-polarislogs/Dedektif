// Kara film gökyüzü: tepe-ufuk-yer geçişi, rüzgârla kayan katmanlı bulutlar (fbm), gece yıldızları (titrek),
// kraterli ay ve halesi (ana ışık gece aydır), gündüz bulut ardında soluk güneş, ufukta kasabanın sis rengi.
// DayNightCycle her karede _SkyTint, _GroundColor, _Exposure, _Night, _MoonColor, _CloudCover verir.
Shader "Dedektif/NoirSky"
{
    Properties
    {
        _SkyTint("Gök rengi", Color) = (0.35, 0.4, 0.5, 1)
        _GroundColor("Ufuk/yer (sis) rengi", Color) = (0.2, 0.22, 0.25, 1)
        _Exposure("Pozlama", Float) = 1
        _Night("Gece (0 gündüz, 1 gece)", Range(0, 1)) = 0
        _MoonColor("Ay rengi", Color) = (0.85, 0.88, 0.95, 1)
        _MoonSize("Ay boyu", Float) = 0.035
        _CloudCover("Bulut örtüsü", Range(0, 1)) = 0.6
        _CloudSpeed("Bulut hızı", Float) = 0.006
        _CloudDark("Bulut koyuluğu", Range(0, 1)) = 0.5
        _StarAmount("Yıldız", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _SkyTint;
                half4 _GroundColor;
                half _Exposure;
                half _Night;
                half4 _MoonColor;
                float _MoonSize;
                half _CloudCover;
                float _CloudSpeed;
                half _CloudDark;
                half _StarAmount;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 dir : TEXCOORD0; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.dir = v.positionOS.xyz;
                return o;
            }

            float Hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float Hash3(float3 p) { p = frac(p * 0.3183099 + 0.1); p *= 17.0; return frac(p.x * p.y * p.z * (p.x + p.y + p.z)); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), u.x), lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), u.x), u.y);
            }
            float Fbm(float2 p)
            {
                float a = 0.5, s = 0.0;
                [unroll] for (int k = 0; k < 5; k++) { s += a * Noise(p); p = p * 2.03 + float2(17.1, 9.2); a *= 0.5; }
                return s;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float up = d.y;
                float3 L = normalize(_MainLightPosition.xyz);
                half night = _Night;

                // ---- Taban gök: tepe koyu, ufuk açık (sis), yer sis rengi ----
                half3 zenith = _SkyTint.rgb * lerp(0.62, 0.32, night);
                half3 horizon = lerp(_SkyTint.rgb, _GroundColor.rgb, 0.55) * lerp(1.05, 0.75, night);
                float hz = saturate(up);
                half3 col = lerp(horizon, zenith, pow(hz, 0.55));
                col = lerp(col, _GroundColor.rgb, saturate(-up * 6.0));
                // ışığın olduğu yanda ufuk ışıması (gün batımı / ay halesi)
                float toL = saturate(dot(d, L) * 0.5 + 0.5);
                col += _MainLightColor.rgb * pow(toL, 6.0) * 0.08 * (1.0 - hz) * lerp(1.0, 0.6, night);

                // ---- Yıldızlar: yalnızca gece, bulut aralarında ----
                half3 stars = 0;
                if (night > 0.02 && up > 0.0)
                {
                    float3 sp = d * 220.0;
                    float3 cell = floor(sp);
                    float h = Hash3(cell);
                    if (h > 0.985)
                    {
                        float3 c = cell + 0.5 + (float3(Hash3(cell + 1.3), Hash3(cell + 2.7), Hash3(cell + 4.1)) - 0.5) * 0.6;
                        float dist = length(sp - c);
                        float tw = 0.65 + 0.35 * sin(_Time.y * (1.5 + h * 6.0) + h * 40.0);
                        stars = (smoothstep(0.42, 0.0, dist) * tw * (h - 0.985) * 66.0) * half3(0.9, 0.93, 1.0);
                    }
                    stars *= night * _StarAmount * saturate(up * 4.0);
                }

                // ---- Ay (gece) / soluk güneş (gündüz) ----
                float cosA = dot(d, L);
                float ang = acos(clamp(cosA, -1.0, 1.0));
                half3 disc = 0;
                if (night > 0.02)
                {
                    float r = _MoonSize;
                    float m = smoothstep(r, r * 0.9, ang);
                    // kraterler: ayın yüzeyinde iki ölçek gürültü
                    float3 t = normalize(cross(L, float3(0, 1, 0.001)));
                    float3 b = cross(L, t);
                    float2 uv = float2(dot(d, t), dot(d, b)) / r;
                    float crater = Fbm(uv * 2.2 + 3.0) * 0.55 + Noise(uv * 7.0) * 0.2;
                    half3 moon = _MoonColor.rgb * (1.25 - crater * 0.75);
                    disc = moon * m * 1.8;
                    // hale
                    disc += _MoonColor.rgb * (exp(-ang / (r * 2.2)) * 0.32 + exp(-ang / (r * 9.0)) * 0.12);
                    disc *= night;
                }
                if (night < 0.98)
                {
                    float s = smoothstep(0.03, 0.022, ang);
                    disc += _MainLightColor.rgb * (s * 1.2 + exp(-ang / 0.09) * 0.18) * (1.0 - night);
                }

                // ---- Bulutlar: düz bir tavana izdüşüm, iki katman, rüzgârla kayar ----
                half cloudA = 0; half3 cloudCol = 0;
                if (up > -0.02)
                {
                    float2 cp = d.xz / (max(up, 0.0) + 0.22);
                    float tm = _Time.y * _CloudSpeed;
                    float n1 = Fbm(cp * 0.9 + float2(tm, tm * 0.35));
                    float n2 = Fbm(cp * 2.1 - float2(tm * 1.7, -tm * 0.6) + n1 * 0.6);
                    float n = n1 * 0.68 + n2 * 0.42;
                    float thr = lerp(0.78, 0.32, _CloudCover);
                    cloudA = smoothstep(thr, thr + 0.28, n);
                    cloudA *= saturate((up + 0.02) * 7.0);          // ufka doğru incelir, sise karışır
                    // aydınlatma: ışığa bakan kenarlar parlar (gümüş astar), gövde koyu
                    float edge = saturate(1.0 - (n - thr) * 2.4);
                    half3 body = lerp(horizon, _GroundColor.rgb, 0.35) * lerp(1.0, 0.45, _CloudDark);
                    half3 rim = (night > 0.5 ? _MoonColor.rgb * 0.55 : _MainLightColor.rgb * 0.5);
                    cloudCol = body + rim * edge * pow(toL, 3.0) * 0.9;
                    cloudCol = lerp(cloudCol, body * 0.6, night * 0.5);
                }

                col += stars;
                col += disc * (1.0 - cloudA * 0.92);
                col = lerp(col, cloudCol, cloudA);
                // ufukta sis bandı: kasabanın sisine yumuşak geçiş
                col = lerp(col, _GroundColor.rgb, saturate(1.0 - abs(up) * 9.0) * 0.55);
                return half4(col * _Exposure, 1);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
