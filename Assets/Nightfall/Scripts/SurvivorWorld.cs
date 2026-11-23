using System.Collections.Generic;
using UnityEngine;

namespace Nightfall
{
    public class SurvivorWorld : MonoBehaviour
    {
        public Transform target;
        public Material ground, alternateGround, stone, wood, flame;
        public int radius = 3;
        public float chunkSize = 16;
        public int ActiveCount => active.Count;
        public int AllocatedCount => allocated;
        public int GeneratedCount { get; private set; }
        readonly Dictionary<Vector2Int, Transform> active = new Dictionary<Vector2Int, Transform>();
        readonly Queue<Transform> available = new Queue<Transform>();
        readonly List<Vector2Int> retired = new List<Vector2Int>();
        Vector2Int center = new Vector2Int(int.MinValue, int.MinValue);
        Mesh floorMesh;
        int allocated;
        void Awake()
        {
            floorMesh = MakeFloor();
            for (int i = 0; i < (radius * 2 + 1) * (radius * 2 + 1); i++) available.Enqueue(CreateChunk());
            Refresh();
        }
        void LateUpdate() { Refresh(); }
        Vector2Int Coordinate(Vector3 position) => new Vector2Int(Mathf.FloorToInt(position.x / chunkSize), Mathf.FloorToInt(position.z / chunkSize));
        public bool HasGround(Vector3 position) => active.ContainsKey(Coordinate(position));
        public void Refresh()
        {
            if (!target || !floorMesh) return;
            Vector2Int next = Coordinate(target.position);
            if (center == next) return;
            center = next;
            retired.Clear();
            foreach (var pair in active) if (Mathf.Abs(pair.Key.x - center.x) > radius || Mathf.Abs(pair.Key.y - center.y) > radius) retired.Add(pair.Key);
            foreach (var key in retired) { var chunk = active[key]; chunk.gameObject.SetActive(false); available.Enqueue(chunk); active.Remove(key); }
            for (int x = -radius; x <= radius; x++) for (int z = -radius; z <= radius; z++) {
                var key = center + new Vector2Int(x,z);
                if (active.ContainsKey(key)) continue;
                var chunk = available.Dequeue();
                Configure(chunk,key); chunk.gameObject.SetActive(true); active.Add(key,chunk); GeneratedCount++;
            }
        }
        Transform CreateChunk()
        {
            var root = new GameObject("Streamed courtyard chunk").transform; root.SetParent(transform,false); allocated++;
            var floor = new GameObject("Seamless stone floor"); floor.transform.SetParent(root,false);
            floor.AddComponent<MeshFilter>().sharedMesh = floorMesh;
            floor.AddComponent<MeshRenderer>().sharedMaterials = new[] {ground,alternateGround};
            for (int i = 0; i < 3; i++) {
                var grave = SurvivorGame.Shape(PrimitiveType.Cube,"Weathered gravestone",stone,root);
                grave.transform.localScale = new Vector3(.8f,1.35f,.45f);
            }
            for(int i=0;i<2;i++) {
                var column = SurvivorGame.Shape(PrimitiveType.Cylinder,"Broken column",stone,root);
                column.transform.localScale = new Vector3(.75f,1.5f,.75f);
                var cap=SurvivorGame.Shape(PrimitiveType.Cube,"Column crown",stone,column.transform);
                cap.transform.localPosition = new Vector3(0,1,0); cap.transform.localScale = new Vector3(1.4f,.15f,1.4f);
            }
            for(int i=0;i<2;i++) {
                var tree = SurvivorGame.Shape(PrimitiveType.Cube,"Ash tree",wood,root);
                tree.transform.localScale = new Vector3(.28f,3.4f,.28f);
                for(int j=0;j<2;j++) {
                    var branch = SurvivorGame.Shape(PrimitiveType.Cube,"Bare branch",wood,tree.transform);
                    branch.transform.localPosition = new Vector3(j==0 ? -1.3f : 1.3f,.18f+j*.13f,0);
                    branch.transform.localScale = new Vector3(5,.045f,.55f);
                    branch.transform.localRotation = Quaternion.Euler(0,0,j==0 ? -12 : 12);
                }
            }
            var lantern=SurvivorGame.Shape(PrimitiveType.Cylinder,"Lantern pedestal",stone,root);
            lantern.transform.localScale=new Vector3(.45f,1,.45f);
            var light=SurvivorGame.Shape(PrimitiveType.Sphere,"Amber lantern",flame,lantern.transform);
            light.transform.localPosition=new Vector3(0,1.25f,0); light.transform.localScale=new Vector3(.65f,.24f,.65f);
            root.gameObject.SetActive(false); return root;
        }
        void Configure(Transform chunk,Vector2Int coordinate)
        {
            chunk.position = new Vector3(coordinate.x * chunkSize,0,coordinate.y * chunkSize);
            chunk.name = $"Courtyard [{coordinate.x}, {coordinate.y}]";
            // Deterministic scenery: revisiting a coordinate restores the same layout.
            var random = new System.Random(unchecked(coordinate.x*73856093 ^ coordinate.y*19349663 ^ 8191));
            for(int i=1;i<chunk.childCount;i++) {
                var prop=chunk.GetChild(i);
                float x=1.5f+(float)random.NextDouble()*(chunkSize-3);
                float z=1.5f+(float)random.NextDouble()*(chunkSize-3);
                // Keep the middle of each chunk open for combat.
                if(Mathf.Abs(x-8)<3)x=x<8 ? 3 : 13;
                prop.localPosition=new Vector3(x,prop.localScale.y*(prop.GetComponent<MeshFilter>().sharedMesh.bounds.size.y)*.5f,z);
                prop.localRotation=Quaternion.Euler(0,(float)random.NextDouble()*360,0);
            }
        }
        Mesh MakeFloor()
        {
            const int divisions=8;
            var vertices=new List<Vector3>();var uv=new List<Vector2>();var even=new List<int>();var odd=new List<int>();
            float tile=chunkSize/divisions;
            for(int x=0;x<divisions;x++)for(int z=0;z<divisions;z++) {
                int index=vertices.Count;
                vertices.Add(new Vector3(x*tile,-.03f,z*tile));vertices.Add(new Vector3(x*tile,-.03f,(z+1)*tile));vertices.Add(new Vector3((x+1)*tile,-.03f,(z+1)*tile));vertices.Add(new Vector3((x+1)*tile,-.03f,z*tile));
                uv.Add(Vector2.zero);uv.Add(Vector2.up);uv.Add(Vector2.one);uv.Add(Vector2.right);
                var triangles=(x+z)%2==0 ? even : odd;triangles.AddRange(new[]{index,index+1,index+2,index,index+2,index+3});
            }
            var mesh=new Mesh {name="Reusable courtyard floor"};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.subMeshCount=2;mesh.SetTriangles(even,0);mesh.SetTriangles(odd,1);mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
        }
        void OnDestroy() { if(floorMesh) Destroy(floorMesh); }
    }
}
