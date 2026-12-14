Shader "PlushPanic/Decal" {
    Properties {
        _Tint ("Tint", Color) = (1,1,1,1)
        _Shape ("Shape", Float) = 0
        _Width ("Width", Float) = .06
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Pass {
            ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Tint;
            float _Shape,_Width;
            struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            v2f vert(appdata_base v) {
                v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy*2-1;return o;
            }
            fixed4 frag(v2f i) : SV_Target {
                float2 p=i.uv;
                float r=length(p);
                float a=pow(saturate(1-dot(p,p)),2.7);
                if (_Shape>.5 && _Shape<2.5) {
                    float border=max(.004,fwidth(r)*.5);
                    a=1-smoothstep(_Width-border,_Width+border,abs(r-.87));
                    if(_Shape>1.5) a*=smoothstep(-.55,-.45,cos(atan2(p.x,p.y)*18+_Time.y*2));
                }
                if (_Shape>2.5 && _Shape<3.5) a=pow(saturate(1-r),2.1);
                if (_Shape>3.5 && _Shape<4.5) a=saturate((1-sqrt(abs(p.x))-sqrt(abs(p.y)))*15);
                if (_Shape>4.5) a=1-smoothstep(.79,1,r);
                return float4(_Tint.rgb,_Tint.a*a);
            }
            ENDCG
        }
    }
}
