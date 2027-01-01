// Kasaba zemini: çim, çamur, parke ve kaya dokularını boyama haritasına göre karıştırır.
// Dokular dünya koordinatından tekrar eder (sokak seviyesinde net kalır); kaya, eğimden kendiliğinden gelir.
// Boyama haritası: R çamur, G parke, B zorunlu kaya, A ıslaklık.
Shader "Dedektif/TownGround"
{
    Properties
    {
        _Splat("Boyama haritası", 2D) = "black" {}
        _GrassD("Çim", 2D) = "gray" {}
        _GrassN("Çim normal", 2D) = "bump" {}
        _MudD("Çamur", 2D) = "gray" {}
        _MudN("Çamur normal", 2D) = "bump" {}
        _CobbleD("Parke", 2D) = "gray" {}
        _CobbleN("Parke normal", 2D) = "bump" {}
        _RockD("Kaya", 2D) = "gray" {}
        _RockN("Kaya normal", 2D) = "bump" {}
        _GrassTint("Çim rengi", Color) = (1,1,1,1)
        _MudTint("Çamur rengi", Color) = (1,1,1,1)
        _CobbleTint("Parke rengi", Color) = (1,1,1,1)
        _RockTint("Kaya rengi", Color) = (1,1,1,1)
        _Tile("Metre başına tekrar: çim, çamur, parke, kaya", Vector) = (0.21, 0.185, 0.39, 0.1)
        _Smooth("Pürüzsüzlük çarpanı: çim, çamur, parke, kaya", Vector) = (0.6, 1.0, 1.1, 0.8)
        _PaintRect("Boyama alanı: x0, z0, 1/genişlik, 1/derinlik", Vector) = (0, 0, 0.01, 0.01)
        _SlopeRock("Kaya eğimi: başlangıç, bitiş (normal.y)", Vector) = (0.86, 0.66, 0, 0)
    }

    HLSLINCLUDE
    #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
    float _DedektifDry;    // global: 0 ıslak (eski), 1 kuru
    float _DedektifSoak;   // global: fazladan su birikintisi
    CBUFFER_START(UnityPerMaterial)
        float4 _Tile;
        float4 _Smooth;
        float4 _PaintRect;
        float4 _SlopeRock;
        half4 _GrassTint;
        half4 _MudTint;
        half4 _CobbleTint;
        half4 _RockTint;
    CBUFFER_END
    ENDHLSL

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

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_Splat); SAMPLER(sampler_Splat);
            TEXTURE2D(_GrassD); SAMPLER(sampler_GrassD);
            TEXTURE2D(_GrassN);
            TEXTURE2D(_MudD);
            TEXTURE2D(_MudN);
            TEXTURE2D(_CobbleD);
            TEXTURE2D(_CobbleN);
            TEXTURE2D(_RockD);
            TEXTURE2D(_RockN);

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS : TEXCOORD1;
                half4 fogAndVertexLight : TEXCOORD2;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(input.positionOS.xyz);
                o.positionCS = p.positionCS;
                o.positionWS = p.positionWS;
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                half3 vertexLight = VertexLighting(p.positionWS, o.normalWS);
                o.fogAndVertexLight = half4(ComputeFogFactor(p.positionCS.z), vertexLight);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float3 ws = i.positionWS;
                float3 n = normalize(i.normalWS);
                float2 xz = ws.xz;

                half4 paint = SAMPLE_TEXTURE2D(_Splat, sampler_Splat, (xz - _PaintRect.xy) * _PaintRect.zw);

                // Dokular: çimde iki ölçek tekrarı gizler, kayada yükseklik dikey uzamayı azaltır
                float2 grassUV = xz * _Tile.x;
                float2 mudUV = xz * _Tile.y;
                float2 cobbleUV = xz * _Tile.z;
                float2 rockUV = (xz + ws.yy * 0.8) * _Tile.w;

                half4 grass = SAMPLE_TEXTURE2D(_GrassD, sampler_GrassD, grassUV);
                half macro = SAMPLE_TEXTURE2D(_GrassD, sampler_GrassD, xz * _Tile.x * 0.13).g;
                half4 mud = SAMPLE_TEXTURE2D(_MudD, sampler_GrassD, mudUV);
                half4 cobble = SAMPLE_TEXTURE2D(_CobbleD, sampler_GrassD, cobbleUV);
                half4 rock = SAMPLE_TEXTURE2D(_RockD, sampler_GrassD, rockUV);

                // Ağırlıklar: parke çamurun, ikisi de çimin üstünde; kaya eğimden gelir ama yol kayayı örter
                half slope = saturate((_SlopeRock.x - n.y) / max(0.001, _SlopeRock.x - _SlopeRock.y));
                half wRock = saturate(max(slope * slope * (3.0 - 2.0 * slope), paint.b));
                half wCobble = paint.g;
                half wMud = paint.r * (1.0 - wCobble);
                wRock *= (1.0 - wCobble) * (1.0 - wMud * 0.85);
                half wGrass = saturate(1.0 - wCobble - wMud - wRock);

                half3 albedo = grass.rgb * _GrassTint.rgb * (0.72 + macro * 0.75) * wGrass
                             + mud.rgb * _MudTint.rgb * wMud
                             + cobble.rgb * _CobbleTint.rgb * wCobble
                             + rock.rgb * _RockTint.rgb * wRock;

                half smooth = grass.a * _Smooth.x * wGrass + mud.a * _Smooth.y * wMud
                            + cobble.a * _Smooth.z * wCobble + rock.a * _Smooth.w * wRock;

                half3 nTS = UnpackNormal(SAMPLE_TEXTURE2D(_GrassN, sampler_GrassD, grassUV)) * wGrass
                          + UnpackNormal(SAMPLE_TEXTURE2D(_MudN, sampler_GrassD, mudUV)) * wMud
                          + UnpackNormal(SAMPLE_TEXTURE2D(_CobbleN, sampler_GrassD, cobbleUV)) * wCobble
                          + UnpackNormal(SAMPLE_TEXTURE2D(_RockN, sampler_GrassD, rockUV)) * wRock;

                // Yağmur: ıslak yerler koyulaşır ve parlar, su birikintisinde normal düzleşir
                // Zaman katmanı (WorldTime): yağmur birikince ıslanır, dinince kurur. İkisi de 0 iken eski davranış.
                half wet = saturate(paint.a * (1.0h - _DedektifDry) + _DedektifSoak * (0.3h + paint.r * 0.45h + paint.g * 0.55h));
                albedo *= lerp(1.0, 0.58, wet);
                smooth = saturate(smooth + wet * 0.62);
                nTS = normalize(half3(nTS.xy * (1.0 - wet * 0.85), max(0.001, nTS.z)));

                float3 t = normalize(float3(1, 0, 0) - n * n.x);
                float3 b = cross(n, t);
                float3 nWS = normalize(t * nTS.x + b * nTS.y + n * nTS.z);

                InputData d = (InputData)0;
                d.positionWS = ws;
                d.positionCS = i.positionCS;
                d.normalWS = nWS;
                d.viewDirectionWS = GetWorldSpaceNormalizeViewDir(ws);
                d.shadowCoord = TransformWorldToShadowCoord(ws);
                d.fogCoord = i.fogAndVertexLight.x;
                d.vertexLighting = i.fogAndVertexLight.yzw;
                d.bakedGI = SampleSH(nWS);
                d.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.positionCS);
                d.shadowMask = half4(1, 1, 1, 1);

                SurfaceData s = (SurfaceData)0;
                s.albedo = albedo;
                s.metallic = 0;
                s.specular = half3(0, 0, 0);
                s.smoothness = smooth;
                s.normalTS = half3(0, 0, 1);
                s.emission = half3(0, 0, 0);
                s.occlusion = 1;
                s.alpha = 1;

                half4 color = UniversalFragmentPBR(d, s);
                color.rgb = MixFog(color.rgb, d.fogCoord);
                color.a = 1;
                return color;
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return o;
            }

            half Frag(Varyings i) : SV_Target { return i.positionCS.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 normalWS : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(input.normalOS);
                return o;
            }

            half4 Frag(Varyings i) : SV_Target { return half4(NormalizeNormalPerPixel(normalize(i.normalWS)), 0); }
            ENDHLSL
        }
    }
    FallBack "Hidden/Universal Render Pipeline/FallbackError"
}
