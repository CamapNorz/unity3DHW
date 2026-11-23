using System.Collections.Generic;
using UnityEngine;

namespace Nightfall.Lessons
{
    // Shared, bounded A* on the XZ plane. Keeps the existing Rigidbody combat,
    // while supporting terrain/obstacle pools without repeatedly baking a mesh.
    [DefaultExecutionOrder(-35)]
    public class ObstacleNavigation : MonoBehaviour
    {
        public static ObstacleNavigation Instance { get; private set; }
        public float cellSize = .8f, clearance = .46f;
        public int maxExpansions = 2048;
        public int Revision { get; private set; }
        public int Searches { get; private set; }
        public int SuccessfulPaths { get; private set; }
        public int LastExpansions { get; private set; }
        public int ObstacleMask { get; private set; }
        readonly Collider[] hits = new Collider[512];
        readonly List<Bounds> obstacles = new List<Bounds>();
        readonly Dictionary<Vector2Int,bool> walkable = new Dictionary<Vector2Int,bool>();
        readonly Dictionary<Vector2Int,float> cost = new Dictionary<Vector2Int,float>();
        readonly Dictionary<Vector2Int,Vector2Int> parent = new Dictionary<Vector2Int,Vector2Int>();
        readonly HashSet<Vector2Int> closed = new HashSet<Vector2Int>();
        readonly List<Entry> heap = new List<Entry>();
        readonly List<Vector3> reverse = new List<Vector3>();
        static readonly Vector2Int[] Neighbors={new Vector2Int(1,0),new Vector2Int(-1,0),new Vector2Int(0,1),new Vector2Int(0,-1),new Vector2Int(1,1),new Vector2Int(1,-1),new Vector2Int(-1,1),new Vector2Int(-1,-1)};
        float refreshAt;
        int signature=int.MinValue;
        PhysicsMaterial slidingMaterial;
        struct Entry { public Vector2Int cell; public float priority; public Entry(Vector2Int c,float p){cell=c;priority=p;} }
        void Awake(){Instance=this;int layer=LayerMask.NameToLayer("NightfallObstacle");ObstacleMask=layer<0?0:1<<layer;RefreshObstacles(true);}
        void Update(){if(Time.unscaledTime>=refreshAt)RefreshObstacles();}
        public void PrepareBody(Collider body)
        {
            if(!slidingMaterial)slidingMaterial=new PhysicsMaterial("Enemy sliding contact"){
                staticFriction=0,dynamicFriction=0,bounciness=0,frictionCombine=PhysicsMaterialCombine.Minimum};
            body.sharedMaterial=slidingMaterial;
        }
        void OnDestroy(){if(Instance==this)Instance=null;if(slidingMaterial)Destroy(slidingMaterial);}
        public void RefreshObstacles(bool force=false)
        {
            refreshAt=Time.unscaledTime+.25f;
            var player=GameManager.Instance?GameManager.Instance.Player:null;
            Vector3 center=player?player.transform.position:Vector3.zero;
            int count=Physics.OverlapBoxNonAlloc(center+Vector3.up*2,new Vector3(72,8,72),hits,Quaternion.identity,ObstacleMask,QueryTriggerInteraction.Ignore);
            int hash=0;
            for(int i=0;i<count;i++){var b=hits[i].bounds;unchecked{hash+=hits[i].GetHashCode()*397 ^ b.center.GetHashCode() ^ b.size.GetHashCode();}}
            if(!force&&hash==signature)return;
            signature=hash;obstacles.Clear();walkable.Clear();Revision++;
            for(int i=0;i<count;i++)if(hits[i].enabled&&hits[i].bounds.max.y>.2f)obstacles.Add(hits[i].bounds);
        }
        Vector2Int Cell(Vector3 p)=>new Vector2Int(Mathf.FloorToInt(p.x/cellSize),Mathf.FloorToInt(p.z/cellSize));
        Vector3 Point(Vector2Int c)=>new Vector3((c.x+.5f)*cellSize,0,(c.y+.5f)*cellSize);
        bool Free(Vector2Int cell)
        {
            if(walkable.TryGetValue(cell,out bool value))return value;
            Vector3 p=Point(cell);value=true;
            foreach(var b in obstacles){float dx=p.x-Mathf.Clamp(p.x,b.min.x,b.max.x),dz=p.z-Mathf.Clamp(p.z,b.min.z,b.max.z);if(dx*dx+dz*dz<clearance*clearance){value=false;break;}}
            walkable[cell]=value;return value;
        }
        public bool Clear(Vector3 from,Vector3 to,float radius=-1)
        {
            Vector3 delta=to-from;delta.y=0;float distance=delta.magnitude;
            if(distance<.01f)return true;
            float r=radius<0?clearance:radius;
            // SphereCast omits an initial overlap. A crowd can push a body into
            // the clearance margin; reject motion further into that obstacle,
            // while still permitting tangential sliding and outward escape.
            foreach(var b in obstacles){
                Vector3 away=new Vector3(from.x-Mathf.Clamp(from.x,b.min.x,b.max.x),0,from.z-Mathf.Clamp(from.z,b.min.z,b.max.z));
                if(away.sqrMagnitude<r*r&&Vector3.Dot(away,delta)<-.0001f)return false;
            }
            return !Physics.SphereCast(from+Vector3.up*.9f,r,delta/distance,out _,distance,ObstacleMask,QueryTriggerInteraction.Ignore);
        }
        bool ClosestFree(Vector3 source,out Vector2Int result)
        {
            result=Cell(source);if(Free(result))return true;
            float best=float.MaxValue;bool found=false;
            for(int r=1;r<=4&&!found;r++)for(int x=-r;x<=r;x++)for(int z=-r;z<=r;z++){
                var c=Cell(source)+new Vector2Int(x,z);float d=(Point(c)-source).sqrMagnitude;
                if(Free(c)&&d<best&&Clear(source,Point(c),.36f)){result=c;best=d;found=true;}
            }
            return found;
        }
        static float Heuristic(Vector2Int a,Vector2Int b){int x=Mathf.Abs(a.x-b.x),z=Mathf.Abs(a.y-b.y);return Mathf.Max(x,z)+.414214f*Mathf.Min(x,z);}
        public bool FindPath(Vector3 from,Vector3 target,List<Vector3> result)
        {
            result.Clear();Searches++;LastExpansions=0;
            if(Clear(from,target)){result.Add(target);SuccessfulPaths++;return true;}
            if(!ClosestFree(from,out var start)||!ClosestFree(target,out var goal))return false;
            cost.Clear();parent.Clear();closed.Clear();heap.Clear();reverse.Clear();
            cost[start]=0;Push(new Entry(start,Heuristic(start,goal)));
            int pad=Mathf.CeilToInt(14/cellSize),minX=Mathf.Min(start.x,goal.x)-pad,maxX=Mathf.Max(start.x,goal.x)+pad,minZ=Mathf.Min(start.y,goal.y)-pad,maxZ=Mathf.Max(start.y,goal.y)+pad;
            bool found=false;
            while(heap.Count>0&&LastExpansions<maxExpansions){
                var current=Pop().cell;if(!closed.Add(current))continue;LastExpansions++;
                if(current==goal){found=true;break;}
                foreach(var step in Neighbors){
                    var next=current+step;if(next.x<minX||next.x>maxX||next.y<minZ||next.y>maxZ||closed.Contains(next)||!Free(next))continue;
                    bool diagonal=step.x!=0&&step.y!=0;
                    if(diagonal&&(!Free(current+new Vector2Int(step.x,0))||!Free(current+new Vector2Int(0,step.y))))continue;
                    float g=cost[current]+(diagonal?1.414214f:1);
                    if(cost.TryGetValue(next,out float old)&&g>=old)continue;
                    cost[next]=g;parent[next]=current;Push(new Entry(next,g+Heuristic(next,goal)));
                }
            }
            if(!found)return false;
            var cursor=goal;reverse.Add(Point(cursor));
            while(cursor!=start&&parent.TryGetValue(cursor,out var previous)){cursor=previous;reverse.Add(Point(cursor));}
            // Greedy visibility smoothing removes grid zigzags, without cutting corners.
            Vector3 anchor=from;int index=reverse.Count-1;
            while(index>=0){int next=index;while(next>0&&Clear(anchor,reverse[next-1]))next--;result.Add(reverse[next]);anchor=reverse[next];index=next-1;}
            if(Clear(anchor,target))result.Add(target);
            SuccessfulPaths++;return true;
        }
        void Push(Entry value)
        {
            heap.Add(value);int i=heap.Count-1;
            while(i>0){int p=(i-1)/2;if(heap[p].priority<=value.priority)break;heap[i]=heap[p];i=p;}heap[i]=value;
        }
        Entry Pop()
        {
            Entry value=heap[0],last=heap[heap.Count-1];heap.RemoveAt(heap.Count-1);if(heap.Count==0)return value;
            int i=0;while(i*2+1<heap.Count){int c=i*2+1;if(c+1<heap.Count&&heap[c+1].priority<heap[c].priority)c++;if(last.priority<=heap[c].priority)break;heap[i]=heap[c];i=c;}heap[i]=last;return value;
        }
    }
}
