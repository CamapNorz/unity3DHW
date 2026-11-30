using UnityEngine;
using System.Collections.Generic;

namespace Nightfall.Lessons
{
    // One bounded visual/damage object per attack. All clocks use scaled battle time.
    public sealed class EnemyThreat : MonoBehaviour
    {
        static Material material;
        static int count;
        static readonly List<EnemyThreat> threats=new List<EnemyThreat>();
        public static int LiveCount=>count;
        public static bool SuppressesHealing(Vector3 point)
        {
            foreach(var t in threats){
                if(!t||t.bolt||t.age<1.4f||t.age>=4.4f)continue;
                Vector3 delta=point-t.transform.position;delta.y=0;
                if(delta.sqrMagnitude<t.radius*t.radius)return true;
            }
            return false;
        }
        DifficultyDirector director;
        LineRenderer line;
        Vector3 direction;
        float age,radius,nextHit;
        bool bolt;
        public static LineRenderer Draw(GameObject owner,Color color,int points)
        {
            if(!material){material=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));material.SetColor("_BaseColor",Color.white);}
            var line=owner.AddComponent<LineRenderer>();line.sharedMaterial=material;line.positionCount=points;
            line.startWidth=line.endWidth=.09f;line.startColor=line.endColor=color;line.useWorldSpace=true;
            return line;
        }
        static EnemyThreat Create(DifficultyDirector source,Vector3 point)
        {
            if(count>=56)return null;
            var t=new GameObject("Enemy telegraphed threat").AddComponent<EnemyThreat>();count++;threats.Add(t);
            t.director=source;t.transform.position=point;return t;
        }
        public static void Mark(DifficultyDirector source,Vector3 point,float radius)
        {
            var t=Create(source,point);if(!t)return;t.radius=radius;t.line=Draw(t.gameObject,new Color(1,.2f,.3f),65);
            t.transform.position=new Vector3(point.x,.13f,point.z);t.Circle(radius);
        }
        public static void Bolt(DifficultyDirector source,Vector3 point,Vector3 direction)
        {
            var t=Create(source,point+Vector3.up*.8f);if(!t)return;t.bolt=true;t.direction=direction.normalized;
            t.line=Draw(t.gameObject,new Color(.85f,.3f,1),2);t.DrawBolt();
        }
        void Circle(float r){for(int i=0;i<=64;i++){float a=i*Mathf.PI/32;line.SetPosition(i,transform.position+new Vector3(Mathf.Cos(a)*r,0,Mathf.Sin(a)*r));}}
        void DrawBolt(){line.SetPosition(0,transform.position);line.SetPosition(1,transform.position-direction*.7f);}
        void Update()
        {
            var s=LessonSession.Instance;
            if(!s||!director||s.State==LessonSession.Phase.Defeat||s.State==LessonSession.Phase.Victory){Destroy(gameObject);return;}
            if(!director.Active)return;
            age+=Time.deltaTime;
            if(bolt){
                Vector3 from=transform.position,to=from+direction*9*Time.deltaTime;
                int mask=LayerMask.GetMask("NightfallObstacle");
                if(Physics.SphereCast(from,.18f,direction,out _,Vector3.Distance(from,to),mask,QueryTriggerInteraction.Ignore)){Destroy(gameObject);return;}
                Vector3 p=s.player.transform.position;p.y=from.y;
                Vector3 segment=to-from;float u=segment.sqrMagnitude>0?Mathf.Clamp01(Vector3.Dot(p-from,segment)/segment.sqrMagnitude):0;
                if((from+segment*u-p).sqrMagnitude<.7f*.7f){s.player.TakeDamage(12);Destroy(gameObject);return;}
                transform.position=to;DrawBolt();if(age>4)Destroy(gameObject);
            }else{
                // A full 1.4 second warning, then a three second damaging zone.
                bool armed=age>=1.4f;
                line.startWidth=line.endWidth=armed?.19f:.075f;
                line.startColor=line.endColor=armed?new Color(1,.12f,.18f):new Color(1,.48f,.25f);
                Circle(radius*(armed?1:.82f+.18f*Mathf.Clamp01(age/1.4f)));
                Vector3 delta=s.player.transform.position-transform.position;delta.y=0;
                if(armed&&age>=nextHit&&delta.sqrMagnitude<radius*radius){s.player.TakeDamage(10);nextHit=age+.6f;}
                if(age>=4.4f)Destroy(gameObject);
            }
        }
        void OnDestroy(){count=Mathf.Max(0,count-1);threats.Remove(this);}
    }
}
