Shader "BoomItYourself/Blast"
{
    Properties { _Layer ("Layer", Float) = 0 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            float _Layer;
            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float age : TEXCOORD1;
            };

            Varyings vert(float4 pos : POSITION, float2 uv : TEXCOORD0, float4 color : COLOR)
            {
                Varyings o;
                o.position = TransformObjectToHClip(pos.xyz);
                o.uv = uv * 2 - 1;
                o.age = 1 - color.a;
                return o;
            }

            float hash(float2 p)
            {
                float3 q = frac(p.xyx * float3(.1031, .1030, .0973));
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            float noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = smoothstep(0, 1, frac(p));
                return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x),
                            lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y);
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 p = input.uv;
                float t = input.age;
                float r = length(p);
                if (_Layer == 1) // Compression wave and short central flash
                {
                    float rim = abs(r - .92);
                    float ring = 1 - smoothstep(.008, .025, rim);
                    float glow = saturate(1 - r);
                    float light = ring + .45 * saturate(1 - 7 * rim) + glow * glow * (5 - 5 * t);
                    return half4(2.5, 1.25 - t, .42, saturate(light) * (1 - t));
                }
                if (_Layer == 2) // Tapered hot streak with a bright tip
                {
                    float u = p.x * .5 + .5;
                    float shape = saturate(1 - abs(p.y) / (.1 + .9 * u)) * u;
                    return half4(3, .35 + 1.5 * u, .04 + u * u, saturate(shape * 2) * (1 - t*t));
                }

                // Roll the surface outward as the white centre cools to cinders and soot.
                float2 q = p * (3.8 - t) + float2(0, -t * 2);
                float billow = noise(q) * .65 + noise(q * 2.3 + t) * .25 + noise(q * 6) * .1;
                float edge = r + .55 * (.5 - billow);
                float heat = saturate(1.45 - edge * .96 - t * 1.72);
                half3 soot = lerp(half3(.028,.015,.035), half3(.24,.115,.105), billow);
                half3 fire = lerp(soot, half3(1.5,.055,.003), smoothstep(.03,.18,heat));
                fire = lerp(fire, half3(2.5,.67,.018), smoothstep(.18,.46,heat));
                fire = lerp(fire, half3(3,2.4,1.35), smoothstep(.46,.77,heat));
                float opacity = (1 - smoothstep(.68,.8,edge)) * (1 - smoothstep(.65,1,t));
                return half4(fire, opacity);
            }
            ENDHLSL
        }
    }
}
