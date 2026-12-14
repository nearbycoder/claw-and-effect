Shader "PlushPanic/Target" {
    Properties { _Tint ("Aim", Color) = (1,1,1,1) }
    SubShader {
        Tags { "Queue"="Transparent+40" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass {
            ZWrite Off ZTest Always Cull Off Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Tint;
            struct v2f {float4 pos:SV_POSITION; float2 aimUv:TEXCOORD0;};
            v2f vert(appdata_base v) {
                v2f o; o.pos=UnityObjectToClipPos(v.vertex);
                o.aimUv=v.texcoord.xy*2-1; return o;
            }
            fixed4 frag(v2f i):SV_Target {
                float2 p=i.aimUv;
                float r=length(p);
                float aa=max(.004,fwidth(r)*.59);
                float wide=clamp(1.57*aa,.025,.054);
                float segment=min(abs(p.x),abs(p.y));
                float d=max(abs(r-.828)-wide,.255-segment);
                float2 t=abs(p);
                float arrow=max(abs(t.x)*1.24+.763-t.y,t.y-.961);
                d=min(d,arrow);
                float a=1-smoothstep(wide*.40-aa,wide*.40+aa,d);
                float outline=1-smoothstep(-aa,aa,d);
                float inner=1-smoothstep(-wide*.64-aa,-wide*.64+aa,d);
                float3 col=lerp(float3(.03,.21,.22),_Tint.rgb,outline);
                col=lerp(col,1,inner*.54);
                return float4(col,a);
            }
            ENDCG
        }
    }
}
