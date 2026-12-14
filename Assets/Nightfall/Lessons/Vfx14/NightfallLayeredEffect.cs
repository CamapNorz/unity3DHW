using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Nightfall.Lessons
{
    // Render-only actor. Damage, radius checks and timing remain in NightfallSpellVfx.
    public sealed class NightfallLayeredEffect:MonoBehaviour
    {
        public enum Style { Wave, Lightning, Beam, Burst, Slash, Field, Meteor, Impact, Orbit }
        public Style Kind { get; private set; }
        public bool Persistent=>Kind==Style.Field||Kind==Style.Meteor;
        public float Age=>age;
        public int Lease { get; private set; }
        readonly List<MeshRenderer> parts=new List<MeshRenderer>();
        readonly List<LineRenderer> lines=new List<LineRenderer>();
        MaterialPropertyBlock block;
        NightfallVfxProfile art;Color tint;float age,life,radius;Vector3 vector;
        ParticleSystem sparks;int visibleParts,visibleLines;float nextMotes;
        static AnimationCurve taper;
        void Awake(){block=new MaterialPropertyBlock();if(taper==null)taper=AnimationCurve.EaseInOut(0,1,1,.08f);}
        static readonly Quaternion Ground=Quaternion.Euler(90,0,0);
        public void Configure(NightfallVfxProfile profile,Style kind,Vector3 p,float size,Color color,float seconds,Vector3 direction)
        {
            art=profile;Kind=kind;transform.position=p;transform.rotation=Quaternion.identity;transform.localScale=Vector3.one;
            tint=color;radius=Mathf.Max(.05f,size);life=Mathf.Max(.02f,seconds);age=0;nextMotes=0;vector=direction;Lease++;
            foreach(var part in parts)part.enabled=false;foreach(var line in lines)line.enabled=false;
            gameObject.SetActive(true);EnsureParticles();sparks.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);sparks.Play();
            if(kind!=Style.Field&&kind!=Style.Meteor)EmitSparks(kind==Style.Burst?40:kind==Style.Wave?48:18);
            Draw();
        }
        void EnsureParticles()
        {
            if(sparks)return;
            var root=new GameObject("Energy embers");root.transform.SetParent(transform,false);sparks=root.AddComponent<ParticleSystem>();
            var main=sparks.main;main.playOnAwake=false;main.loop=true;main.simulationSpace=ParticleSystemSimulationSpace.World;main.maxParticles=96;main.gravityModifier=.12f;main.useUnscaledTime=false;
            var emission=sparks.emission;emission.enabled=false;var shape=sparks.shape;shape.enabled=false;
            var colors=sparks.colorOverLifetime;colors.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(1,0),new GradientAlphaKey(.7f,.3f),new GradientAlphaKey(0,1)});colors.color=gradient;
            var size=sparks.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,0));
            var renderer=root.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=art.energy;renderer.renderMode=ParticleSystemRenderMode.Stretch;renderer.lengthScale=.65f;renderer.velocityScale=.045f;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
        }
        void EmitSparks(int amount)
        {
            amount=Mathf.Min(amount,art.maximumParticlesPerEffect);
            for(int i=0;i<amount;i++){
                float a=i*2.399963f+age*3;float spread=.4f+.6f*Mathf.Abs(Mathf.Sin(i*7.13f));Vector3 d=new Vector3(Mathf.Cos(a),.25f+.7f*spread,Mathf.Sin(a));
                bool orbit=Kind==Style.Field||Kind==Style.Orbit;
                var emit=new ParticleSystem.EmitParams{position=transform.position+(orbit?new Vector3(d.x,.06f,d.z)*radius:Vector3.up*.3f),velocity=orbit?Vector3.up*(.5f+spread):d*Mathf.Min(6,radius*1.2f)*spread,startLifetime=orbit?.65f:Mathf.Min(.8f,life),startSize=.025f+spread*.04f,startColor=Color.Lerp(tint,Color.white,.25f)};
                sparks.Emit(emit,1);
            }
        }
        MeshRenderer Part(Mesh mesh,Material material,Vector3 position,Quaternion rotation,Vector3 scale,Color color)
        {
            MeshRenderer r;
            if(visibleParts<parts.Count)r=parts[visibleParts];else{var go=new GameObject("VFX layer "+visibleParts,typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(transform,false);r=go.GetComponent<MeshRenderer>();r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;parts.Add(r);}
            visibleParts++;r.enabled=true;r.sharedMaterial=material;r.GetComponent<MeshFilter>().sharedMesh=mesh;
            r.transform.SetLocalPositionAndRotation(position,rotation);r.transform.localScale=scale;
            block.Clear();block.SetColor("_Tint",color);block.SetFloat("_Intensity",art.brightness);r.SetPropertyBlock(block);return r;
        }
        void Sprite(Material material,Vector3 p,float diameter,Quaternion rotation,Color color)=>Part(art.quad,material,p,rotation,new Vector3(diameter,diameter,1),color);
        LineRenderer Line(float width,Color color,int points)
        {
            LineRenderer l;
            if(visibleLines<lines.Count)l=lines[visibleLines];else{var go=new GameObject("Arc filament "+visibleLines);go.transform.SetParent(transform,false);l=go.AddComponent<LineRenderer>();l.useWorldSpace=false;l.shadowCastingMode=ShadowCastingMode.Off;l.receiveShadows=false;l.numCapVertices=2;lines.Add(l);}
            visibleLines++;l.enabled=true;l.sharedMaterial=art.energy;l.positionCount=points;l.widthMultiplier=width;l.startColor=l.endColor=color;l.widthCurve=taper;return l;
        }
        Color Fade(Color c,float alpha){c.a=alpha;return c;}
        void Halo(float r,float y,float spin,Color color,float thickness=1)
        {
            Part(art.halo,art.energy,new Vector3(0,y,0),Quaternion.Euler(0,spin,0),new Vector3(r,thickness,r),color);
        }
        void Draw()
        {
            visibleParts=visibleLines=0;float t=Mathf.Clamp01(age/life),fade=1-t;float fast=Mathf.Sin(Mathf.Min(1,t*2)*Mathf.PI*.5f);
            if(Kind==Style.Wave){
                bool ice=tint.b>tint.r;float r=radius*Mathf.Sin(t*Mathf.PI*.5f);
                if(!ice){
                    Sprite(art.blood,new Vector3(0,.16f,0),r*2.34f,Ground*Quaternion.Euler(0,0,-age*38),Fade(Color.white,Mathf.Pow(fade,.8f)));
                    Sprite(art.blood,new Vector3(0,.34f,0),r*1.76f,Ground*Quaternion.Euler(0,0,age*70+70),Fade(new Color(1,.4f,.5f),fade*.65f));
                    for(int i=0;i<3;i++){float y=.3f+i*.6f;Halo(r*(.6f+i*.12f),y,age*50+i*50,Fade(tint,fade*.45f));}
                }else{
                    Halo(r,.13f,0,Fade(tint,fade*.9f));Halo(r*.86f,.25f,25,Fade(Color.white,fade*.6f));
                    for(int i=0;i<12;i++){float a=i*Mathf.PI/6;Vector3 p=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*r*.94f;p.y=.07f;
                        Part(art.crystal,art.energy,p,Quaternion.Euler(18*Mathf.Cos(a),i*30,18*Mathf.Sin(a)),new Vector3(.14f,.2f+Mathf.Sin(t*Mathf.PI)*1.15f,.14f),Fade(Color.Lerp(tint,Color.white,.35f),fade*.95f));}
                }
                // A vertical, open crown gives the ground wave real height.
                if(!ice)for(int i=0;i<8;i++){float a=i*Mathf.PI/4;Part(art.crystal,art.energy,new Vector3(Mathf.Cos(a)*r,.2f,Mathf.Sin(a)*r),Quaternion.Euler(20,i*45,25),new Vector3(.08f,Mathf.Sin(t*Mathf.PI)*1.7f,.08f),Fade(tint,fade*.65f));}
            }else if(Kind==Style.Lightning||Kind==Style.Beam){
                Vector3 axis=vector;Vector3 side=Vector3.Cross(axis.normalized,Vector3.up).normalized;if(side.sqrMagnitude<.1f)side=Vector3.right;
                int count=Kind==Style.Beam?28:18;float width=Kind==Style.Beam?.065f:.065f;
                for(int layer=0;layer<3;layer++){
                    var l=Line(width*(layer==0?1:layer==1?.24f:.65f)*(1-.75f*t),Fade(layer==1?Color.white:tint,fade*(layer==2?.3f:1)),count);
                    for(int i=0;i<count;i++){float u=i/(float)(count-1);float jitter=Mathf.Sin(i*9.7f+Mathf.Floor(age*24)*3.1f)*Mathf.Sin(u*Mathf.PI);float curl=Kind==Style.Beam?.32f:.25f;Vector3 p=axis*u+side*jitter*curl+Vector3.up*Mathf.Cos(i*4.7f+age*30)*curl*Mathf.Sin(u*Mathf.PI);l.SetPosition(i,p);}
                }
                for(int branch=0;branch<3;branch++){
                    float u=.25f+branch*.23f;var l=Line(.045f,Fade(tint,fade*.8f),5);Vector3 start=axis*u,end=start+side*(branch%2==0?1:-1)*(.6f+radius*.3f)+Vector3.up*.6f;
                    for(int j=0;j<5;j++)l.SetPosition(j,Vector3.Lerp(start,end,j/4f)+Vector3.up*Mathf.Sin(j*8+age*20)*.15f);
                }
                if(Kind==Style.Beam){
                    Vector3 normal=Camera.main?Camera.main.transform.forward:Vector3.forward;
                    Vector3 up=Vector3.Cross(normal,axis).normalized;if(up.sqrMagnitude<.01f)up=Vector3.up;
                    Part(art.quad,art.lance,axis*.5f,Quaternion.LookRotation(normal,up),new Vector3(axis.magnitude*1.14f,radius*4.2f,1),Fade(Color.white,Mathf.Pow(fade,.6f)));
                    var rotation=Quaternion.LookRotation(axis.sqrMagnitude>.01f?axis:Vector3.forward);
                    Sprite(art.sigil,Vector3.zero,1.8f*(1+.4f*t),rotation*Quaternion.Euler(0,0,age*150),Fade(Color.white,fade));
                    for(int i=1;i<=3;i++)Sprite(art.sigil,axis*(i/4f),1.2f,rotation*Quaternion.Euler(0,0,-age*100+i*30),Fade(new Color(.65f,.7f,1),fade*.4f));
                }else Sprite(art.smoke,axis,.55f*fast,CameraRotation(),Fade(Color.white,fade));
            }else if(Kind==Style.Slash||Kind==Style.Orbit){
                float angle=Mathf.Atan2(vector.x,vector.z)*Mathf.Rad2Deg;
                if(Kind==Style.Orbit){for(int i=0;i<3;i++){float a=(age*160+i*120)*Mathf.Deg2Rad;var p=new Vector3(Mathf.Cos(a),.1f,Mathf.Sin(a))*radius;Sprite(art.crescent,p,1.9f,Quaternion.Euler(70,-a*Mathf.Rad2Deg,0),Fade(new Color(1,.35f,.55f),fade));}}
                else{
                    float size=radius*2*(.75f+.25f*fast);var rot=Quaternion.Euler(78,angle+Mathf.Lerp(-25,20,t),0);
                    Sprite(art.crescent,new Vector3(0,.65f,0),size,rot,Fade(Color.white,Mathf.Pow(fade,.6f)));
                    Sprite(art.crescent,new Vector3(0,.95f,-.13f),size*.9f,rot*Quaternion.Euler(0,0,-8),Fade(new Color(.6f,.3f,1),fade*.45f));
                }
            }else if(Kind==Style.Field){
                float envelope=Mathf.Min(Mathf.Clamp01(age*5),Mathf.Clamp01((life-age)*2));
                Sprite(art.sigil,new Vector3(0,.13f,0),radius*2.18f,Ground*Quaternion.Euler(0,0,age*14),Fade(Color.white,envelope*.82f));
                Halo(radius*.68f,.35f,-age*35,Fade(tint,envelope*.6f));
                // Eight rising crystals and an overhead inclined orbit, leaving the center clear.
                for(int i=0;i<8;i++){float a=(i*45+age*16)*Mathf.Deg2Rad;Vector3 p=new Vector3(Mathf.Cos(a)*radius*.87f,1+.3f*Mathf.Sin(age*3+i),Mathf.Sin(a)*radius*.87f);
                    Part(art.crystal,art.energy,p,Quaternion.Euler(0,age*55+i*45,0),new Vector3(.09f,.85f,.09f),Fade(Color.Lerp(tint,Color.white,.25f),envelope*.8f));}
                Part(art.halo,art.energy,new Vector3(0,2.6f,0),Quaternion.Euler(18,age*24,8),new Vector3(radius*.42f,1,radius*.42f),Fade(new Color(.9f,.45f,1),envelope*.4f));
                Sprite(art.sigil,new Vector3(0,3.5f,0),1.9f,CameraRotation()*Quaternion.Euler(0,0,-age*25),Fade(Color.white,envelope*.8f));
                Sprite(art.smoke,new Vector3(0,3.5f,0),1.6f,CameraRotation(),new Color(.005f,.002f,.012f,envelope));
                Quaternion facing=Quaternion.FromToRotation(Vector3.up,Camera.main?Camera.main.transform.forward:Vector3.forward);
                Part(art.halo,art.energy,new Vector3(0,3.5f,0),facing,new Vector3(.78f,1,.78f),new Color(1,.63f,.2f,envelope));
                if(age>=nextMotes){nextMotes=age+.18f;EmitSparks(7);}
            }else if(Kind==Style.Meteor){
                float fall=Mathf.Pow(t,1.65f);Vector3 head=new Vector3(3*(1-fall),12*(1-fall)+.3f,0);
                Halo(radius,.12f,age*70,Fade(tint,.6f));Halo(radius*.55f,.15f,-age*150,Fade(new Color(1,.7f,.3f),.5f));
                Sprite(art.sigil,new Vector3(0,.09f,0),radius*1.4f,Ground*Quaternion.Euler(0,0,age*90),Fade(new Color(1,.45f,.1f),.45f));
                Part(art.rock,art.smoke,head,Quaternion.Euler(age*180,age*90,age*150),Vector3.one*.7f,new Color(.26f,.10f,.07f,1));
                Part(art.crystal,art.energy,head,Quaternion.Euler(0,0,-17),new Vector3(.32f,1.3f,.32f),new Color(1,.42f,.08f,.95f));
                var l=Line(.65f,new Color(1,.21f,.015f,.8f),3);l.SetPosition(0,head);l.SetPosition(1,head+new Vector3(.3f,2,0));l.SetPosition(2,head+new Vector3(1,5,0));
                var core=Line(.13f,new Color(1,.85f,.4f,1),2);core.SetPosition(0,head);core.SetPosition(1,head+Vector3.up*2.6f);
                Sprite(art.smoke,head,1.7f,CameraRotation(),new Color(1,.3f,.025f,.7f));
            }else if(Kind==Style.Impact){
                Halo(radius*fast,.14f,0,Fade(tint,fade));
                for(int i=0;i<8;i++){float a=i*Mathf.PI/4;Vector3 p=new Vector3(Mathf.Cos(a)*radius*t,(1-t)*Mathf.Sin(t*Mathf.PI)*radius*.7f,Mathf.Sin(a)*radius*t);
                    Part(art.rock,art.smoke,p,Quaternion.Euler(i*40+age*180,i*70,age*220),Vector3.one*(.12f+radius*.035f)*fade,new Color(.28f,.13f,.12f,fade));}
                Sprite(art.smoke,Vector3.up*.4f,radius*.8f*(.3f+t),CameraRotation(),Fade(tint,fade*.3f));
            }
            // Surplus cached renderers from a previous style stay hidden when reused.
            for(int i=visibleParts;i<parts.Count;i++)parts[i].enabled=false;
            for(int i=visibleLines;i<lines.Count;i++)lines[i].enabled=false;
        }
        Quaternion CameraRotation()=>Camera.main?Camera.main.transform.rotation:Quaternion.identity;
        void Update(){if(Time.timeScale==0)return;age+=Time.deltaTime;if(age>=life){Release();return;}Draw();}
        public void Release(){if(sparks)sparks.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);gameObject.SetActive(false);}
    }
}
