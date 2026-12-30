// Göl suyu: iki yönlü rüzgâr dalgacıkları (gürültüden normal), fresnel ile gök/sis yansıması, ana ışıktan (gece ay)
// suya uzanan titrek ışık yolu, yağmur damlası halkaları, kıyıya doğru açılan koyu derinlik rengi. Sis uygulanır.
Shader "Dedektif/Water"
{
    Properties
    {
        _DeepColor("Derin su", Color) = (0.02, 0.03, 0.035, 1)
        _ShallowColor("Sığ su", Color) = (0.06, 0.08, 0.08, 1)
        _ReflColor("Yansıyan gök", Color) = (0.25, 0.28, 0.32, 1)
        _WaveScale("Dalga ölçeği", Float) = 0.18
        _WaveSpeed("Dalga hızı", Float) = 0.35
        _WaveStrength("Dalga gücü", Range(0, 1)) = 0.45
        _Gloss("Parlaklık üssü", Float) = 380
        _Streak("Işık yolu", Float) = 2.2
        _Rain("Yağmur halkaları", Range(0, 1)) = 0.3
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _DeepColor;
                half4 _ShallowColor;
                half4 _ReflColor;
                float _WaveScale;
                float _WaveSpeed;
                half _WaveStrength;
                float _Gloss;
                half _Streak;
                half _Rain;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 positionWS : TEXCOORD0; half fog : TEXCOORD1; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(v.positionOS.xyz);
                o.positionCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.fog = ComputeFogFactor(p.positionCS.z);
                return o;
            }

            float Hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), u.x), lerp(Hash(i + float2(0, 1)), Hash(i + float2(1, 1)), u.x), u.y);
            }
            float Waves(float2 p, float t)
            {
                float h = Noise(p + float2(t, t * 0.6)) * 0.55;
                h += Noise(p * 2.3 - float2(t * 1.3, -t * 0.4)) * 0.3;
                h += Noise(p * 5.1 + float2(-t * 0.7, t * 1.9)) * 0.15;
                return h;
            }
            // yağmur damlası halkaları: her hücrede zamanla genişleyen bir halka
            float Ripples(float2 p, float t)
            {
                float2 cell = floor(p), f = frac(p) - 0.5;
                float r = 0;
                [unroll] for (int k = 0; k < 2; k++)
                {
                    float2 c = cell + float2(k * 0.5, k * 0.37);
                    float h = Hash(c);
                    float ph = frac(t * (0.6 + h * 0.5) + h * 7.0);
                    float2 o = float2(Hash(c + 3.1), Hash(c + 7.7)) - 0.5;
                    float d = length(f - o * 0.6);
                    r += sin(saturate(1.0 - abs(d - ph * 0.45) * 22.0) * 3.14159) * (1.0 - ph);
                }
                return r;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 ws = i.positionWS;
                float t = _Time.y * _WaveSpeed;
                float2 p = ws.xz * _WaveScale;
                float e = 0.08;
                float h = Waves(p, t);
                float hx = Waves(p + float2(e, 0), t), hz = Waves(p + float2(0, e), t);
                float2 grad = float2(hx - h, hz - h) / e * _WaveStrength;
                if (_Rain > 0.01)
                {
                    float2 rp = ws.xz * 1.6;
                    float r0 = Ripples(rp, _Time.y), rx = Ripples(rp + float2(0.02, 0), _Time.y), rz = Ripples(rp + float2(0, 0.02), _Time.y);
                    grad += float2(rx - r0, rz - r0) / 0.02 * 0.012 * _Rain;
                }
                float3 n = normalize(float3(-grad.x, 1.0, -grad.y));
                float3 V = normalize(GetWorldSpaceViewDir(ws));
                Light L = GetMainLight();

                float fres = pow(1.0 - saturate(dot(n, V)), 4.0) * 0.85 + 0.06;
                // derinlik izlenimi: kameradan uzaklaştıkça sığ tona, yakında koyu
                float dist = length(_WorldSpaceCameraPos.xz - ws.xz);
                half3 body = lerp(_DeepColor.rgb, _ShallowColor.rgb, saturate(h * 0.6 + 0.2));
                half3 refl = lerp(_ReflColor.rgb, unity_FogColor.rgb, saturate(dist / 220.0));
                half3 col = lerp(body, refl, fres);

                // ışık yolu (ay / güneş): yatayda dar, uzakta uzayan titrek parıltı
                float3 H = normalize(L.direction + V);
                float nh = saturate(dot(n, H));
                half spec = pow(nh, _Gloss) * 2.2 + pow(nh, _Gloss * 0.08) * 0.05 * _Streak;
                spec *= saturate(dist / 25.0) * 0.8 + 0.2; // ayak dibinde göz kamaştırmasın
                col += L.color * spec * saturate(L.direction.y * 3.0 + 0.2);
                col = MixFog(col, i.fog);
                return half4(col, 1);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
