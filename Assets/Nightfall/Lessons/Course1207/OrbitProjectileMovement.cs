using UnityEngine;
namespace Nightfall.Lessons
{
    public sealed class OrbitProjectileMovement:IProjectileMovement
    {
        readonly Transform center;readonly float radius,speed;float angle,age;
        Renderer[] renderers;MaterialPropertyBlock block;
        public OrbitProjectileMovement(Transform center,float radius,float speed){this.center=center;this.radius=radius;this.speed=speed;}
        public void Begin(Rigidbody body)
        {
            body.linearVelocity=Vector3.zero;Vector3 d=body.position-center.position;angle=Mathf.Atan2(d.z,d.x);
            renderers=body.GetComponentsInChildren<Renderer>();block=new MaterialPropertyBlock();block.SetColor("_BaseColor",new Color(.55f,.35f,1));foreach(var r in renderers)r.SetPropertyBlock(block);
        }
        public void Step(Rigidbody body,float delta)
        {
            if(!center)return;age+=delta;angle+=speed*Mathf.Deg2Rad*delta;
            float r=Mathf.Lerp(.6f,radius,Mathf.Clamp01(age/.35f));
            body.linearVelocity=Vector3.zero;body.MovePosition(center.position+new Vector3(Mathf.Cos(angle)*r,.9f,Mathf.Sin(angle)*r));
        }
        public void End(Rigidbody body){if(body)body.linearVelocity=Vector3.zero;if(renderers!=null)foreach(var r in renderers)if(r)r.SetPropertyBlock(null);}
    }
}
