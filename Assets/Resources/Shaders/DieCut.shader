Shader "PlushPanic/DieCut" {
    Properties { [PerRendererData] _MainTex ("Artwork", 2D)="white" {} }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZTest [unity_GUIZTestMode] ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            struct Input {float4 pos:POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
            struct Out {float4 pos:SV_POSITION;float4 c:COLOR;float2 uv:TEXCOORD0;};
            Out vert(Input v){Out o;o.pos=UnityObjectToClipPos(v.pos);o.c=v.c;o.uv=v.uv;return o;}
            fixed4 frag(Out i):SV_Target{
                float2 uv=i.uv;
                float2 stepUV=_MainTex_TexelSize.xy*5.05;
                float4 art=tex2D(_MainTex,uv);
                float border=art.a, drop=0;
                for(int j=0;j<8;j++){
                    float phase=j*.785398;
                    float2 d=float2(cos(phase),sin(phase))*stepUV;
                    border=max(border,tex2D(_MainTex,uv+d).a);
                    if(j<5)drop=max(drop,tex2D(_MainTex,uv+d+float2(0,stepUV.y*1.72)).a);
                }
                float3 color=lerp(float3(.22,.08,.04),float3(1,.968,.837),saturate(border*1.9));
                color=lerp(color,art.rgb*i.c.rgb,art.a);
                return float4(color,max(drop*.38,border)*i.c.a);
            }
            ENDCG
        }
    }
}
