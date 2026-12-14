using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace PlushPanic
{
    public sealed partial class ToyArt
    {
        // Preserve the colors and finishes of all static trim in one vertex stream.
        // Only the moving hatch, decals and animated lights stay separate.
        public Mesh CombineCabinet(Transform root,Transform hatch,int layer=0)
        {
            var positions=new List<Vector3>(64000);
            var normals=new List<Vector3>(64000);
            var colors=new List<Color32>(64000);
            var properties=new List<Vector3>(64000);
            var triangles=new List<int>(300000);
            var points=new List<Vector3>();var dirs=new List<Vector3>();
            var palette=new List<Color32>();var data=new List<Vector3>();var indices=new List<int>();
            foreach(var filter in root.GetComponentsInChildren<MeshFilter>())
            {
                var tr=filter.transform;
                var mesh=filter.sharedMesh;
                if(!mesh||!mesh.isReadable||tr.IsChildOf(hatch))continue;
                var renderer=filter.GetComponent<Renderer>();
                if(renderer.sharedMaterial!=solid)continue;
                var matrix=root.worldToLocalMatrix*tr.localToWorldMatrix;
                var normal=matrix.inverse.transpose;
                renderer.GetPropertyBlock(block);
                var color=block.HasColor(Tint)?block.GetColor(Tint):Color.white;
                float finish=block.HasFloat(Finish)?block.GetFloat(Finish):-1;
                int first=positions.Count;
                mesh.GetVertices(points);mesh.GetNormals(dirs);mesh.GetColors(palette);
                mesh.GetUVs(0,data);mesh.GetTriangles(indices,0);
                for(int j=0;j<points.Count;j++){
                    positions.Add(matrix.MultiplyPoint3x4(points[j]));
                    normals.Add(normal.MultiplyVector(dirs[j]).normalized);
                    colors.Add((Color)palette[j]*color);
                    var info=data[j];if(finish>=0)info.x=finish;
                    properties.Add(info);
                }
                foreach(int index in indices)triangles.Add(index+first);
                renderer.enabled=false;
            }
            var result=new Mesh{name="Painted cabinet",indexFormat=IndexFormat.UInt32};
            result.SetVertices(positions);result.SetNormals(normals);result.SetColors(colors);
            result.SetUVs(0,properties);result.SetTriangles(triangles,0,true);
            result.UploadMeshData(true);
            var obj=Group(root,"Baked shell",Vector3.zero);
            obj.gameObject.layer=layer;
            obj.gameObject.AddComponent<MeshFilter>().sharedMesh=result;
            var combined=obj.gameObject.AddComponent<MeshRenderer>();combined.sharedMaterial=solid;
            combined.shadowCastingMode=ShadowCastingMode.Off;combined.receiveShadows=false;
            combined.reflectionProbeUsage=ReflectionProbeUsage.Off;combined.lightProbeUsage=LightProbeUsage.Off;
            return result;
        }
    }
}
