Shader "Hidden/Reverie/Village Cel"
{
    Properties
    {
        _MainTex ("Albedo", 2D) = "white" {}
        _Color ("Albedo Tint", Color) = (1,1,1,1)
        _TextureWeight ("Texture Detail", Range(0,1)) = .8
        _Ground ("Ground Grain", Float) = 0
        _Palette ("Warm Light and Cool Shadow", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _Palette, _TextureWeight, _Ground;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 normal : TEXCOORD0;
                float2 uv : TEXCOORD1;
                float2 ground : TEXCOORD2;
            };

            Varyings Vert(appdata_base v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
                o.ground = mul(unity_ObjectToWorld, v.vertex).xz;
                return o;
            }

            float GroundGrain(float2 p)
            {
                float patches = sin(p.x * 3.3 + p.y) * sin(p.y * 4.2 - p.x * .8);
                float2 cell = floor(p * 24);
                float flecks = frac(sin(dot(cell, float2(127.1, 311.7))) * 43758.5453);
                return .93 + .045 * step(.1, patches) + .035 * step(.92, flecks);
            }

            fixed4 Frag(Varyings i) : SV_Target
            {
                float light = dot(normalize(i.normal), normalize(float3(-.48, .82, -.32)));
                float mid = step(.12, light);
                float bright = step(.67, light);
                float shade = .57 + .23 * mid + .20 * bright;
                float3 texel = tex2D(_MainTex, i.uv).rgb;
                float3 albedo = lerp(1, texel, _TextureWeight) * _Color.rgb *
                    lerp(1, GroundGrain(i.ground), _Ground);
                float3 cel = sqrt(saturate(albedo)) * shade;
                float3 shapes = floor(pow(saturate(albedo), .78) * 16 + .5) / 16;
                float3 cool = shapes * float3(.53, .60, .72) + float3(.059, .039, .065);
                float3 warm = shapes * float3(.94, .92, .80) + float3(.065, .067, .055);
                float3 palette = lerp(lerp(cool, (cool + warm) * .5, mid), warm, bright);
                return fixed4(lerp(cel, palette, _Palette), 1);
            }
            ENDCG
        }
    }
}
