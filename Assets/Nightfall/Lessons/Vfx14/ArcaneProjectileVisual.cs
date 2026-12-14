using UnityEngine;
using UnityEngine.Rendering;
namespace Nightfall.Lessons
{
    // Attached only to v14 templates; original collider, movement and pooling are untouched.
    public sealed class ArcaneProjectileVisual:MonoBehaviour
    {
        TrailRenderer trail;Transform core;Vector3 lastPosition;bool built;
        public TrailRenderer Trail=>trail;
        void OnEnable(){if(!built&&NightfallVfxDirector.Ready)Build();lastPosition=transform.position;if(trail){trail.Clear();trail.emitting=true;}}
        void Build()
        {
            built=true;var art=NightfallVfxDirector.Instance.profile;
            foreach(var renderer in GetComponentsInChildren<Renderer>(true))renderer.enabled=false;
            var go=new GameObject("Arcane bolt crystal",typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(transform,false);core=go.transform;var scale=transform.lossyScale;core.localScale=new Vector3(.16f/Mathf.Max(.001f,scale.x),.55f/Mathf.Max(.001f,scale.y),.16f/Mathf.Max(.001f,scale.z));core.localRotation=Quaternion.Euler(90,0,0);
            go.GetComponent<MeshFilter>().sharedMesh=art.crystal;var r=go.GetComponent<MeshRenderer>();r.sharedMaterial=art.energy;r.shadowCastingMode=ShadowCastingMode.Off;
            var block=new MaterialPropertyBlock();block.SetColor("_Tint",new Color(1,.25f,.4f,1));block.SetFloat("_Intensity",2);r.SetPropertyBlock(block);
            var tail=new GameObject("Ribbon trail");tail.transform.SetParent(transform,false);trail=tail.AddComponent<TrailRenderer>();trail.sharedMaterial=art.energy;trail.time=.22f;trail.minVertexDistance=.06f;trail.widthMultiplier=.28f;trail.widthCurve=AnimationCurve.Linear(0,1,1,0);trail.numCapVertices=2;trail.shadowCastingMode=ShadowCastingMode.Off;
            var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(new Color(1,.6f,.65f),0),new GradientColorKey(new Color(.75f,.015f,.19f),1)},new[]{new GradientAlphaKey(.9f,0),new GradientAlphaKey(0,1)});trail.colorGradient=gradient;
        }
        void LateUpdate(){if(!built&&NightfallVfxDirector.Ready)Build();if(!built||Time.timeScale==0)return;Vector3 delta=transform.position-lastPosition;if(delta.sqrMagnitude>.0001f)core.rotation=Quaternion.LookRotation(delta)*Quaternion.Euler(90,0,0);lastPosition=transform.position;}
        void OnDisable(){if(trail){trail.emitting=false;trail.Clear();}}
    }
}
