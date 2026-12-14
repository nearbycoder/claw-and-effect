using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.Collections.Generic;
using System.IO;

namespace PlushPanic
{
    // The library is made in Art/sculpt.py. One mesh and one draw per plush,
    // including its stitched expression, fabric, trim and bead eyes.
    public sealed partial class ToyArt : IDisposable
    {
        readonly Dictionary<string,Mesh> meshes = new Dictionary<string,Mesh>();
        readonly Dictionary<string,Mesh> hulls = new Dictionary<string,Mesh>();
        readonly Material solid, translucent, cursor;
        readonly MaterialPropertyBlock block = new MaterialPropertyBlock();
        readonly Texture2D nap;
        public static readonly int Tint=Shader.PropertyToID("_Tint"), Paint=Shader.PropertyToID("_Paint"),
            Trim=Shader.PropertyToID("_Trim"), Glow=Shader.PropertyToID("_Glow"), Gold=Shader.PropertyToID("_Gold"),
            Finish=Shader.PropertyToID("_Finish"), Shape=Shader.PropertyToID("_Shape"), Width=Shader.PropertyToID("_Width");

        public ToyArt()
        {
            solid=new Material(Resources.Load<Shader>("Shaders/Confection"));
            translucent=new Material(Resources.Load<Shader>("Shaders/Decal"));
            cursor=new Material(Resources.Load<Shader>("Shaders/Reticle"));
            nap=MakeFleece();
            solid.SetTexture("_Nap",nap);
            var asset=Resources.Load<TextAsset>("Models/Arcade");
            using (var r=new BinaryReader(new MemoryStream(asset.bytes)))
            {
                if(new string(r.ReadChars(4))!="CLW3")throw new InvalidDataException("Incorrect plush mesh version");
                int count=r.ReadInt32();
                for(int i=0;i<count;i++)
                {
                    string name=new string(r.ReadChars(r.ReadUInt16()));
                    int n=r.ReadInt32(),m=r.ReadInt32();
                    var pos=new Vector3[n];var norms=new Vector3[n];var cols=new Color32[n];
                    var data=new Vector3[n]; var indices=new int[m];
                    for(int v=0;v<n;v++)
                    {
                        pos[v]=new Vector3(r.ReadInt16(),r.ReadInt16(),r.ReadInt16())/8192f;
                        norms[v]=new Vector3(r.ReadSByte(),r.ReadSByte(),r.ReadSByte())/127f;
                        cols[v]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),255);
                        data[v]=new Vector3(r.ReadByte(),r.ReadByte(),r.ReadByte()/255f);
                        r.ReadByte();
                    }
                    for(int j=0;j<m;j++)indices[j]=r.ReadUInt16();
                    var mesh=new Mesh { name=name };
                    mesh.vertices=pos;mesh.normals=norms;mesh.colors32=cols;
                    mesh.SetUVs(0,data);mesh.SetTriangles(indices,0,true);mesh.UploadMeshData(i<Catalog.Count);
                    meshes.Add(name,mesh);
                    var points=new Vector3[r.ReadUInt16()];var faces=new int[r.ReadUInt16()];
                    if(points.Length==0)continue;
                    for(int j=0;j<points.Length;j++)points[j]=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                    for(int j=0;j<faces.Length;j++)faces[j]=r.ReadUInt16();
                    var hull=new Mesh{name=name+" stuffing",vertices=points,triangles=faces};
                    hulls.Add(name,hull);
                }
            }
            Resources.UnloadAsset(asset);
            var quad=new Mesh {name="Decal"};
            quad.vertices=new[]{new Vector3(-.5f,-.5f),new Vector3(.5f,-.5f),new Vector3(.5f,.5f),new Vector3(-.5f,.5f)};
            quad.uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};
            quad.triangles=new[]{0,1,2,2,3,0};
            quad.UploadMeshData(true);meshes["decal"]=quad;
        }

        static Texture2D MakeFleece()
        {
            const int size=256;
            var tex=new Texture2D(size,size,TextureFormat.RGBA32,true,true){name="Fleece",anisoLevel=2};
            var pixels=new Color32[size*size];
            var rng=new System.Random(82319);
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                int i=y*size+x;
                var value=rng.Next(256);
                pixels[i]=new Color32((byte)value,(byte)((value+pixels[Math.Max(0,i-size)].r+pixels[Math.Max(0,i-size-1)].r)/3),0,255);
            }
            tex.SetPixels32(pixels);tex.Apply(true,true);return tex;
        }

        public static Color Hex(string rgb,float alpha=1)
        {
            if(rgb==null)return Color.clear;
            int v=Convert.ToInt32(rgb,16);
            return new Color((v>>16&255)/255f,(v>>8&255)/255f,(v&255)/255f,alpha);
        }
        public static Transform Group(Transform parent,string name,Vector3 pos)
        {
            var t=new GameObject(name).transform;
            t.SetParent(parent,false);t.localPosition=pos;return t;
        }
        public Transform Part(Transform parent,string key, Vector3 pos,Vector3 scale,
                              string tint=null,int finish=-1,string paint=null,string trim=null,bool gilded=false)
        {
            var obj=Group(parent,key,pos);
            obj.localScale=scale;
            obj.gameObject.AddComponent<MeshFilter>().sharedMesh=meshes[key];
            var renderer=obj.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=key=="decal"?translucent:solid;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
            renderer.lightProbeUsage=LightProbeUsage.Off;
            block.Clear();
            if(tint!=null)block.SetColor(Tint,Hex(tint));
            if(finish!=-1)block.SetFloat(Finish,finish);
            if(paint!=null)block.SetColor(Paint,Hex(paint));
            if(trim!=null)block.SetColor(Trim,Hex(trim));
            if(gilded)block.SetFloat(Gold,1);
            renderer.SetPropertyBlock(block);
            return obj;
        }

        public Transform Reticle(Transform parent)
        {
            var reticle=Part(parent,"decal",Vector3.zero,Vector3.one);
            reticle.GetComponent<Renderer>().sharedMaterial=cursor;
            return reticle;
        }
        public Transform Decal(Transform parent,Vector3 pos,Vector2 size,Color col,int shape=0,bool ground=true,float width=.05f)
        {
            var obj=Part(parent,"decal",pos,new Vector3(size.x,size.y,1));
            if(ground)obj.localRotation=Quaternion.Euler(90,0,0);
            var renderer=obj.GetComponent<Renderer>();
            block.Clear();block.SetFloat(Shape,shape);block.SetColor(Tint,col);block.SetFloat(Width,width);
            renderer.SetPropertyBlock(block);
            return obj;
        }
        public void Set(Transform obj,int key,Color value)
        {
            Renderer r=obj.GetComponent<Renderer>();
            r.GetPropertyBlock(block);block.SetColor(key,value);r.SetPropertyBlock(block);
        }
        public void Set(Transform obj,int key,float value)
        {
            Renderer r=obj.GetComponent<Renderer>();
            r.GetPropertyBlock(block);block.SetFloat(key,value);r.SetPropertyBlock(block);
        }
        static readonly int[] Near={Shader.PropertyToID("_Near0"),Shader.PropertyToID("_Near1"),
            Shader.PropertyToID("_Near2"),Shader.PropertyToID("_Near3")};
        public void Contact(Transform obj,Vector4[] neighbors)
        {
            var renderer=obj.GetComponent<Renderer>();
            renderer.GetPropertyBlock(block);
            for(int j=0;j<4;j++)block.SetVector(Near[j],neighbors[j]);
            renderer.SetPropertyBlock(block);
        }
        public bool HasModel(string key)=>meshes.ContainsKey(key);
        public Mesh Hull(string key)=>hulls[key];
        public Bounds Bounds(string key)=>meshes[key].bounds;
        public void Dispose()
        {
            foreach(var m in meshes.Values)UnityEngine.Object.Destroy(m);
            foreach(var m in hulls.Values)UnityEngine.Object.Destroy(m);
            UnityEngine.Object.Destroy(nap);
            UnityEngine.Object.Destroy(solid);
            UnityEngine.Object.Destroy(translucent);
            UnityEngine.Object.Destroy(cursor);
        }
    }
}
