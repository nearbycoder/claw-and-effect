Shader "PlushPanic/Confection" {
    Properties {
        _Nap ("Fleece", 2D) = "gray" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _Paint ("Dyed fleece", Color) = (1,1,1,0)
        _Trim ("Trim", Color) = (1,1,1,0)
        _Finish ("Finish", Float) = -1
        _Glow ("Shimmer", Float) = 0
        _Gold ("Gilding", Float) = 0
    }
    SubShader {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" "DisableBatching"="True" }
        Pass {
          CGPROGRAM
          #pragma vertex vert
          #pragma fragment frag
          #pragma target 3.0
          #include "UnityCG.cginc"
          sampler2D _Nap;
          float4 _Tint, _Paint, _Trim;
          float _Finish, _Glow, _Gold;
          float4 _Near0,_Near1,_Near2,_Near3;
          float occlusion(float3 world,float4 neighbor) {
              float3 d=neighbor.xyz-world;
              float k=saturate((neighbor.w*1.73-length(d))*2.12);
              return k*k*.36;
          }
          struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; fixed4 color : COLOR; float3 uv : TEXCOORD0; };
          struct varyings {
              float4 pos:SV_POSITION;
              float3 obj:TEXCOORD0;
              float3 norm:TEXCOORD1;
              float3 eye:TEXCOORD2;
              fixed4 tint:COLOR;
              float2 values:TEXCOORD3;
              float3 world:TEXCOORD4;
          };
          varyings vert(appdata v) {
              varyings o;
              o.pos=UnityObjectToClipPos(v.vertex);
              o.obj=v.vertex.xyz;
              o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
              o.norm=UnityObjectToWorldNormal(v.normal);
              o.eye=UnityWorldSpaceViewDir(v.vertex);
              float3 baseCol=v.color.rgb;
              if (v.uv.y>.5 && v.uv.y<1.5) baseCol=lerp(baseCol,_Paint.rgb,_Paint.a);
              if (v.uv.y>1.5) baseCol=lerp(baseCol,_Trim.rgb,_Trim.a);
              float ao=occlusion(o.world,_Near0)+occlusion(o.world,_Near1)+
                  occlusion(o.world,_Near2)+occlusion(o.world,_Near3);
              o.tint=float4(baseCol*_Tint.rgb*(1-min(.49,ao)),v.uv.z);
              o.values=float2(_Finish<0?v.uv.x:_Finish,v.uv.y);
              return o;
          }
          float3 stripe(float3 dir,float3 center,float3 stretch) {
              float3 diff=(dir-center)*stretch;
              return float3(1,.986,.94)*pow(saturate(1-dot(diff,diff)),3);
          }
          fixed4 frag(varyings i):SV_Target {
              float3 n=normalize(i.norm);
              float3 v=normalize(i.eye);
              float finish=i.values.x;
              float fleece=1-step(.5,finish);
              float velour=1-step(.45,abs(finish-5));
              float shine=step(1.5,finish)*(1-velour);
              float metallic=1-step(.48,abs(finish-3));
              float lamp=1-step(.48,abs(finish-4));
              float3 col=i.tint.rgb;
              float ao=saturate(i.tint.a*1.14);
              float3 key=normalize(float3(-.53,.81,-.52));
              float3 fill=normalize(float3(.62,.24,-.42));
              float3 back=normalize(float3(.48,.69,.67));
              float ndv=saturate(dot(n,v));
              float side=pow(1-ndv,2.4);
              float nl=dot(key,n);
              float3 amb=lerp(float3(.615,.443,.443),float3(.84,.925,1.),saturate(n.y*.49+.5));
              float3 lit=.40*amb+.584*saturate(nl*.64+.45)*float3(1.08,1,.93)+
                  .21*saturate(dot(n,fill)*.64+.34)*float3(.86,.97,1.);
              lit+=float3(.14,.072,.02)*saturate(-n.y);
              lit+=.11*pow(saturate(dot(n,back)),2.);
              float3 reflectDir=reflect(-v,n);
              float3 h=normalize(key+v);
              float spec=saturate(dot(h,n));
              float sparkle=pow(spec,44)*.28+pow(spec,144)*.42;
              float3 stripLight=stripe(reflectDir,float3(-.66,.55,-.55),float3(1.32,4.,1.8))*.55+
                      stripe(reflectDir,float3(.87,.32,-.4),float3(2.1,1.05,2.8))*.42;
              float3 material=col*lit;
              float3 env=lerp(float3(.45,.36,.28),float3(.88,.99,1),smoothstep(-.1,.09,reflectDir.y));
              env*=1.-.39*smoothstep(.21,.265,abs(reflectDir.x+.52))*(1.-smoothstep(.41,.54,abs(reflectDir.x+.52)));
              material=lerp(material,col*(env+.19),metallic*.76);
              material+=shine*(sparkle*float3(1,.975,.88)+stripLight+.07*pow(spec,5));
              material+=shine*side*float3(.17,.195,.18);

              float2 uv=i.obj.xy+i.obj.z*float2(.451,.707);
              uv=lerp(uv,i.obj.xz+i.obj.y*float2(.18,.32),velour);
              float2 nap=tex2D(_Nap,uv*lerp(.56,5.2,velour)).rg-.5;
              float fuzzy=nap.x*.17+nap.y*.115;
              material*=1+(fleece+velour)*fuzzy;
              material+=fleece*(.086*pow(spec,6)+side*(.32+nap.x*.18)*float3(1,.895,.79));
              material+=velour*side*.115;
              material+=side*saturate(dot(n,back)+.25)*float3(.31,.182,.082);
              material*=lerp(float3(.39,.17,.13),1,ao);
              // Diffuse skylight in the bay. The rear and side panels receive less
              // light than the merchandise, with a warm bounce below each lamp row.
              float3 w=i.world;
              float wall=max(abs(w.x)-4.35,w.z-1.94);
              float edge=smoothstep(.05,1.54,wall);
              float ground=1.-smoothstep(.0,.42,w.y);
              float foot=1.-smoothstep(.0,.135,w.y);
              float ceiling=saturate(1.-smoothstep(3.8,7.,w.y));
              float corner=1-smoothstep(0.,1.98,length(float2(abs(w.x)-5.48,w.z-2.52)));
              float3 shade=lerp(float3(1,.985,.965),float3(.81,.848,.882),edge);
              shade*=1-.14*ground-.10*foot-.13*(1-ceiling);
              shade+=corner*float3(.265,.112,.004);
              shade*=1-.19*edge*ground;
              float edgeLight=1.-smoothstep(0.,.98,abs(w.z-3.03));
              shade*=1-edgeLight*(.09+.15*max(0.,1.-abs(w.y-.3)));
              shade+=.067*saturate(1.-length(w.xz*float2(.17,.31)));
              if(abs(w.x)<30) material*=shade;
              material=lerp(material, col+float3(.16,.15,.095),lamp);
              float3 extra=max(0.,material-.80);
              material=min(material,.80)+extra/(1.+extra*3.88);
              material+=_Glow*(.38+.62*side)*float3(1,.95,.65);
              if(_Gold>.01) {
                  float wave=sin(i.obj.x*7+i.obj.y*8-_Time.y*3);
                  material+=_Gold*(smoothstep(.87,.99,wave)*.15+side*.3)*float3(1,.84,.38);
              }
              return float4(material,1);
          }
          ENDCG
        }
    }
}
