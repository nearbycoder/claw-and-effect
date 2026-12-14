Shader "PlushPanic/Candy" {
    Properties {
        [PerRendererData] _MainTex ("Sprite", 2D)="white" {}
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZTest [unity_GUIZTestMode] ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            struct vIn {float4 pos:POSITION; float4 color:COLOR;float4 shape:TEXCOORD1;float2 xy:TEXCOORD0;};
            struct vOut {float4 pos:SV_POSITION;float4 color:COLOR;float4 shape:TEXCOORD1;float2 xy:TEXCOORD0;};
            vOut vert(vIn v){vOut o;o.pos=UnityObjectToClipPos(v.pos);o.color=v.color;o.xy=v.xy;o.shape=v.shape;return o;}
            float dist(float2 p,float2 ext,float r){
                float2 q=abs(p)-ext+r;
                return length(max(q,0))+min(max(q.x,q.y),0)-r;
            }
            fixed4 frag(vOut i):SV_Target {
                float2 p=i.xy, s=i.shape.xy;
                float r=i.shape.z,kind=i.shape.w;
                float d=dist(p,s,r);
                float aa=clamp(fwidth(d)*.62,.45,3);
                float a=1-smoothstep(-aa,aa,d);
                float3 paint=i.color.rgb;
                if(kind<.5)return float4(paint,a*i.color.a);
                float v=saturate(.5+p.y/(2*s.y));
                float2 n=p/s;
                float3 color=paint;
                float shadow=0;
                if(kind<1.5 || kind>3.5){
                    float trim=kind>3.5?4.8:clamp(s.y*.197,6,10);
                    float3 clearCoat=lerp(float3(.74,.51,.30),float3(1,.948,.793),smoothstep(0,.55,v));
                    clearCoat+=.18*exp(-abs(d+trim*.31)*.9)*v;
                    clearCoat=lerp(clearCoat,float3(.31,.158,.098),.68*smoothstep(-1.6,-.2,d));
                    clearCoat+=float3(.174,.115,.084)*smoothstep(-trim+2,-trim+4,-abs(d))*saturate(-n.y);
                    float edge=d+trim;
                    color*=.83+.24*v;
                    color+=float3(.11,.086,.048)*smoothstep(.3,1,v);
                    color=lerp(color,color*float3(.63,.52,.46),.67*smoothstep(-3,0,edge));
                    color+=.215*exp(-abs(edge+4.)*.83)*max(0,n.y);
                    color+=float3(.04,.037,.03)*smoothstep(.05,.49,n.y);
                    color=lerp(clearCoat,color,1-smoothstep(-aa,aa,edge));
                    shadow=(1-smoothstep(-3,7,dist(p+float2(-.5,4.8),s,r)))*.39;
                }else if(kind<2.5){
                    color*=.91+v*.144;
                    color*=1-.19*smoothstep(-4,-.5,d);
                    color+=.182*exp(-abs(d+2.5)*.95)*max(0,n.y);
                    shadow=(1-smoothstep(-1.,3.,dist(p+float2(0,3.),s,r)))*.26;
                }else{
                    color=lerp(color*1.16,color,saturate(.85-v*.45));
                    color*=1-.12*smoothstep(-3.,-.5,d);
                }
                float opacity=a+(1-a)*shadow;
                return float4(lerp(float3(.148,.094,.103),color,a/max(opacity,.001)),i.color.a*opacity);
            }
            ENDCG
        }
    }
}
