Shader "PlushPanic/Trimmings" {
    Properties { [PerRendererData] _MainTex ("Sprite", 2D) = "white" {} }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZTest [unity_GUIZTestMode] ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            struct Input {float4 pos:POSITION;float4 c:COLOR;float4 shape:TEXCOORD1;float2 xy:TEXCOORD0;float4 ink:TEXCOORD2;};
            struct Out {float4 pos:SV_POSITION;float4 c:COLOR;float4 shape:TEXCOORD1;float2 xy:TEXCOORD0;float4 ink:TEXCOORD2;};
            Out vert(Input v){Out o;o.pos=UnityObjectToClipPos(v.pos);o.c=v.c;o.xy=v.xy;o.shape=v.shape;o.ink=v.ink;return o;}
            float boxdist(float2 p,float2 sz,float r){
                float2 q=abs(p)-sz+r;
                return length(max(q,0))+min(max(q.x,q.y),0)-r;
            }
            float band(float at,float halfwidth,float aa){return 1.-smoothstep(halfwidth-aa,halfwidth+aa,abs(at));}
            float2 repeatCell(float2 p,float width){return (frac(p/width+.5)-.5)*width;}
            float dots(float2 p,float width,float size,float aa){
                p.x+=floor(p.y/width+.5)*width*.5;
                return 1-smoothstep(size-aa,size+aa,length(repeatCell(p,width)));
            }
            float dash(float2 p,float2 s,float r,float d,float inset,float aa) {
                float2 edge=abs(p)-s+r;
                float straight=edge.y>edge.x?p.x:p.y;
                float strokeMask=band(d+inset,1.08,aa);
                float visible=1.-smoothstep(-1,4,min(edge.x,edge.y));
                return visible*strokeMask*band(frac(straight/15+.5)-.5,.302,aa/15);
            }
            fixed4 frag(Out i):SV_Target {
                float2 p=i.xy,s=max(i.shape.xy,.01);
                float r=i.shape.z,k=i.shape.w;
                float3 col=i.c.rgb,ink=i.ink.rgb;
                float2 uv=p/s;
                float v=saturate(uv.y*.5+.5);
                float d=boxdist(p,s,r);
                float aa=clamp(fwidth(d)*.63,.33,3.1);
                float shadow=0.;
                float3 shadowTint=float3(.145,.065,.09);
                float3 cream=float3(1.,.949,.79);
                if(k<1.5){
                    // Cushion with a stitched edge, sunk seam and a little fabric nap.
                    float vgrain=sin(p.x*2.13+p.y*.59)*sin(p.y*2.78-p.x*.69)*.012;
                    col*=.91+v*.12+vgrain;
                    col=lerp(col,col*.68,.63*smoothstep(-7.,-2.,d));
                    col+=smoothstep(-8.,-2.,d)*float3(.17,.147,.108)*v;
                    col=lerp(col,ink,dash(p,s,r,d,10,aa)*.86);
                    shadow=(1.-smoothstep(-2.,6.,boxdist(p+float2(0,4),s,r)))*.34;
                }else if(k<2.5){
                    // Letterpress paper. The printed dots run diagonally between rows.
                    col=lerp(col,ink,(1.-v)*.42+.19*dots(p,22,1.61,aa));
                    col*=1.-.11*smoothstep(-3.,-.3,d);
                    col+=.075*band(d+2,1.,aa)*v;
                    shadow=(1.-smoothstep(0.,2.9,boxdist(p+float2(0,3.5),s,r)))*.29;
                }else if(k<3.5){
                    // Two genuine semicircular ticket punches and a printed rule.
                    float bite=clamp(s.y*.235,5.,17.);
                    d=max(d,bite-length(float2(abs(p.x)-s.x,p.y)));
                    col=lerp(ink,col,.58+.41*v);
                    col=lerp(col,ink,.41*band(d+5.7,1.,aa));
                    col*=1.-.15*smoothstep(-3.,.2,d);
                    shadow=(1.-smoothstep(-.5,4.,d+p.y/max(s.y,1.)*3.3))*.23;
                }else if(k<4.5){
                    // Rounded canvas scallops and alternating coloured awning slats.
                    float width=s.x/7.5;
                    float index=floor(p.x/width+.5);
                    float x=p.x-index*width;
                    float scallop=.49*width;
                    float bottom=-p.y-s.y+scallop;
                    float trim=length(float2(x,max(bottom,0.)))-scallop;
                    d=max(d,bottom>0.?trim:bottom-1.);
                    col=lerp(col,ink,step(.5,frac(index*.5)*2.));
                    float beam=1.-pow(saturate(abs(x)/scallop),3.);
                    col*=.85+.12*beam+.07*v;
                    col+=.075*band(p.y-s.y+7.,2.,aa);
                    col*=1.-.13*smoothstep(-6.,0.,d);
                    col+=.085*band(d+5.,1.,aa);
                    shadow=.34*(1.-smoothstep(-1.,6.,d-4.));
                }else if(k<5.5){
                    // A polished plunger with a thick, rounded lower lip.
                    float bevel=clamp(s.y*.23,3.,11.);
                    float2 inner=float2(p.x,p.y-bevel*.44);
                    float disk=boxdist(inner,s-float2(1.,bevel*.54),max(0.,r-bevel*.49));
                    float3 face=col*(.92+.125*v);
                    face+=.165*pow(saturate(v),3.);
                    face+=.135*band(disk+3.,1.55,aa)*v;
                    face+=.053*smoothstep(.03,.12,uv.y);
                    face-=.078*smoothstep(-4.,.5,disk);
                    col=lerp(ink,face,1-smoothstep(-aa,aa,disk));
                    col+=.09*band(d+1.8,1.2,aa)*v;
                    shadow=.31*(1.-smoothstep(-1.,4.,boxdist(p+float2(0,3.8),s,r)));
                }else if(k<6.5){
                    // A dovetail pennant. Pointed both ways for a folded ribbon.
                    d=max(d,abs(p.x)-s.x+.55*max(0.,s.y-abs(p.y)));
                    col*=.83+.19*v;
                    col=lerp(col,ink,.43*band(abs(p.y)-s.y+5.,1.,aa));
                    shadow=(1.-smoothstep(-1.,3.,d+uv.y*3.))*.39;
                }else if(k<7.5){
                    float rays=atan2(p.y,p.x+.0001)*15.;
                    float lum=1.-saturate(length(uv*float2(.75,.94))*.89);
                    col=lerp(col,ink,.056+.77*lum+.126*smoothstep(-.07,.07,sin(rays)));
                    col+=.067*dots(p,34.,2.1,aa);
                }else if(k<8.5){
                    float polka=dots(p,30.,2.5,aa);
                    float bright=pow(saturate(1.-length(uv*float2(.5,.78))),2.);
                    col=lerp(col,ink,v*.77+bright*.15);
                    col+=polka*.065;
                }else if(k<9.5){
                    float radius=length(uv*float2(.78,.84));
                    float2 cell=abs(repeatCell(p,87.))/11.;
                    float star=1.-smoothstep(.92,1.08,sqrt(cell.x)+sqrt(cell.y));
                    col=lerp(col,ink,.35+.56*saturate(radius));
                    col+=star*.102+.048*dots(p+41.,87.,3.,aa);
                }else if(k<10.5){
                    d=(sqrt(abs(uv.x))+sqrt(abs(uv.y))-1.)*min(s.x,s.y);
                    col=lerp(col,ink,v*.6);
                }else if(k<11.5){
                    float stripe=frac((p.x+p.y*.66)/18.);
                    col=lerp(col,ink,.44*band(stripe-.5,.249,aa/18.));
                    d+=max(0.,abs(p.x)-s.x+3.)*.9*(sin(p.y*1.12)+1.);
                }else if(k<12.5){
                    float strokeMask=band(d+4.4,1.18,aa);
                    float slot=dot(uv,uv);
                    col=lerp(col,ink,saturate(.87-.55*v+.18*slot));
                    col=lerp(col,ink,smoothstep(-4.,-.4,d));
                    col+=strokeMask*.22*saturate(1.-v);
                }else if(k<13.5){
                    float rim=band(d+2.7,2.2,aa);
                    float seam=dash(p,s,r,d,8,aa);
                    col*=1.+.083*(v-.55);
                    col=lerp(col,ink,.9*rim+.7*seam);
                }else if(k<14.5){
                    float2 norm=uv;
                    float arg=atan2(norm.y,norm.x+.0001);
                    d=(length(norm)-.92-.061*sin(arg*14.))*min(s.x,s.y);
                    col=lerp(col,ink,saturate(.26*(1.-v)+.48*band(d+4.2,1.8,aa)));
                    shadow=(1.-smoothstep(-1.,4.,d+uv.y*3.))*.33;
                }else{
                    // Open chevron used on the physical Drop button.
                    d=(abs(uv.y+.22-abs(uv.x)*.76)-.355)*s.y;
                }
                float cover=1.-smoothstep(-aa,aa,d);
                if(k>14.5)cover*=1.-smoothstep(-aa,aa,abs(p.x)-s.x);
                float op=cover+(1.-cover)*shadow;
                return float4(lerp(shadowTint,col,cover/max(.001,op)),i.c.a*op);
            }
            ENDCG
        }
    }
}
