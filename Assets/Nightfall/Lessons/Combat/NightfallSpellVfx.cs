using System.Collections.Generic;
using UnityEngine;

namespace Nightfall.Lessons
{
    // Shared unlit additive material; bounded geometry and scaled lifetimes.
    // No light/shadow generators or camera flashes. Gameplay uses EnemyUnit.
    public sealed class NightfallSpellVfx:MonoBehaviour
    {
        public static readonly Color Crimson=new Color(1,.10f,.30f),Ice=new Color(.3f,.65f,1),Violet=new Color(.7f,.25f,1),Fire=new Color(1,.4f,.1f);
        static Material shared;
        static Texture2D feather;
        static readonly List<NightfallSpellVfx> active=new List<NightfallSpellVfx>();
        public static int ActiveCount=>active.Count;
        readonly List<LineRenderer> lines=new List<LineRenderer>();
        float age,life,radius,tick,damage;
        int kind;
        Color tint;
        Vector3 origin,direction;
        NightfallArsenal arsenal;
        bool enhanced;NightfallLayeredEffect visual;int visualLease;
        static NightfallSpellVfx Create(string name,Vector3 p,Color color,float seconds,int mode)
        {
            if(active.Count>=72){int index=active.FindIndex(f=>f&&f.kind!=4&&f.kind!=5);if(index>=0){var oldest=active[index];active.RemoveAt(index);oldest.gameObject.SetActive(false);Destroy(oldest.gameObject);}}
            if(!shared){
                shared=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                feather=new Texture2D(2,32,TextureFormat.RGBA32,false);feather.name="Spell energy falloff";feather.wrapMode=TextureWrapMode.Clamp;
                for(int y=0;y<32;y++){float alpha=Mathf.Pow(1-Mathf.Abs(y/31f*2-1),1.7f);for(int x=0;x<2;x++)feather.SetPixel(x,y,new Color(1,1,1,alpha));}feather.Apply();shared.SetTexture("_BaseMap",feather);
                shared.SetFloat("_Surface",1);shared.SetFloat("_Blend",2);shared.SetFloat("_SrcBlend",(float)UnityEngine.Rendering.BlendMode.SrcAlpha);shared.SetFloat("_DstBlend",(float)UnityEngine.Rendering.BlendMode.One);shared.SetFloat("_ZWrite",0);shared.SetColor("_BaseColor",Color.white);shared.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");shared.renderQueue=3000;
            }
            var fx=new GameObject(name).AddComponent<NightfallSpellVfx>();fx.transform.position=p;fx.origin=p;fx.tint=color;fx.life=seconds;fx.kind=mode;active.Add(fx);return fx;
        }
        void OnDestroy(){if(visual&&visual.Lease==visualLease)visual.Release();active.Remove(this);if(active.Count==0&&shared){Destroy(shared);shared=null;if(feather)Destroy(feather);feather=null;}}
        LineRenderer Line(float width,Color color,int count)
        {
            var go=new GameObject("Energy filament");go.transform.SetParent(transform,false);var l=go.AddComponent<LineRenderer>();l.sharedMaterial=shared;l.useWorldSpace=false;l.positionCount=count;l.widthMultiplier=width;l.numCapVertices=3;l.startColor=color;l.endColor=color;l.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;l.receiveShadows=false;lines.Add(l);return l;
        }
        void Circle(LineRenderer l,float r,float y,float rotate=0,float arc=360)
        {for(int i=0;i<l.positionCount;i++){float a=(rotate+arc*i/(l.positionCount-1))*Mathf.Deg2Rad;l.SetPosition(i,new Vector3(Mathf.Cos(a)*r,y,Mathf.Sin(a)*r));}}
        public static void Ring(Vector3 p,float radius,Color color,float life)
        {
            if(NightfallVfxDirector.Ready){NightfallVfxDirector.Emit(NightfallLayeredEffect.Style.Wave,p,radius,color,life);return;}
            var fx=Create("Expanding spell wave",p,color,life,0);fx.radius=radius;fx.Line(.15f,color,65);fx.Line(.045f,Color.white,65);fx.Line(.08f,color,65);
        }
        public static void Lightning(Vector3 from,Vector3 to)
        {
            if(NightfallVfxDirector.Ready){NightfallVfxDirector.Emit(NightfallLayeredEffect.Style.Lightning,from,1,Ice,.32f,to-from);return;}
            var fx=Create("Forked lightning",from,Ice,.32f,1);var l=fx.Line(.09f,Ice,11);var core=fx.Line(.025f,Color.white,11);
            for(int i=0;i<11;i++){var p=Vector3.Lerp(Vector3.zero,to-from,i/10f);if(i>0&&i<10)p+=Random.insideUnitSphere*.32f;l.SetPosition(i,p);core.SetPosition(i,p);}
        }
        public static void Beam(Vector3 from,Vector3 to,Color color,float width,float life)
        {
            if(NightfallVfxDirector.Ready){NightfallVfxDirector.Emit(NightfallLayeredEffect.Style.Beam,from,width,color,life,to-from);return;}
            var fx=Create("Thunder lance",from,color,life,1);var l=fx.Line(width,color,2);l.SetPosition(0,Vector3.zero);l.SetPosition(1,to-from);var core=fx.Line(width*.18f,Color.white,2);core.SetPosition(0,Vector3.zero);core.SetPosition(1,to-from);
        }
        public static void Burst(Vector3 p,float radius,Color color,int count)
        {
            if(NightfallVfxDirector.Ready){NightfallVfxDirector.Emit(NightfallLayeredEffect.Style.Burst,p,radius,color,.65f);return;}
            var fx=Create("Spell sparks",p,color,.65f,2);fx.radius=radius;
            for(int i=0;i<count;i++){var l=fx.Line(.04f,color,2);Vector3 d=Quaternion.Euler(0,i*360f/count,0)*Vector3.forward;d.y=Random.Range(.08f,.55f);l.SetPosition(0,d*.3f);l.SetPosition(1,d*.55f);}
        }
        public static void Slash(Vector3 p,Vector3 forward,float radius)
        {
            if(NightfallVfxDirector.Ready){NightfallVfxDirector.Emit(NightfallLayeredEffect.Style.Slash,p,radius,Violet,.45f,forward);return;}
            var fx=Create("Crescent reaper",p+Vector3.up*.9f,Violet,.45f,3);fx.radius=radius;fx.direction=forward;fx.Line(.26f,Violet,41);fx.Line(.05f,Color.white,41);
        }
        public static void Field(Vector3 p,float radius,float duration,NightfallArsenal owner)
        {
            var fx=Create("Eclipse sanctuary",p,Violet,duration,4);fx.radius=radius;fx.arsenal=owner;
            if(NightfallVfxDirector.Ready){fx.enhanced=true;fx.visual=NightfallVfxDirector.Emit(NightfallLayeredEffect.Style.Field,p,radius,Violet,duration);fx.visualLease=fx.visual?fx.visual.Lease:0;return;}
            fx.Line(.12f,Violet,65);fx.Line(.05f,Crimson,65);fx.Line(.07f,Violet,25);
            for(int i=0;i<8;i++)fx.Line(.08f,Violet,2);
            Ring(p,radius,Violet,.6f);
        }
        public static void Meteor(Vector3 p,float radius,float damage,NightfallArsenal owner)
        {
            var fx=Create("Falling star telegraph",p,Fire,.75f,5);fx.radius=radius;fx.damage=damage;fx.arsenal=owner;
            if(NightfallVfxDirector.Ready){fx.enhanced=true;fx.visual=NightfallVfxDirector.Emit(NightfallLayeredEffect.Style.Meteor,p,radius,Fire,.75f);fx.visualLease=fx.visual?fx.visual.Lease:0;return;}
            fx.Line(.06f,Fire,65);fx.Line(.60f,Fire,2);fx.Line(.10f,Color.white,2);fx.Line(.45f,Fire,17);
        }
        void Update()
        {
            // Upgrade, pause and results freeze both damage and effect lifetime.
            if(Time.timeScale==0)return;
            if(enhanced){
                age+=Time.deltaTime;
                if(kind==4){tick-=Time.deltaTime;if(tick<=0&&arsenal){tick=.5f;arsenal.FieldTick(origin,radius);}}
                if(age>=life){
                    if(kind==5&&arsenal){arsenal.DamageCircle(origin,radius,damage,0);NightfallVfxDirector.Emit(NightfallLayeredEffect.Style.Impact,origin,radius,Fire,.75f);Burst(origin+Vector3.up*.5f,radius,Fire,32);}
                    Destroy(gameObject);
                }
                return;
            }
            age+=Time.deltaTime;float t=Mathf.Clamp01(age/life),fade=1-t;
            if(kind==0){for(int i=0;i<lines.Count;i++)Circle(lines[i],radius*Mathf.Sin(t*Mathf.PI*.5f)*(1-i*.045f),.15f+i*.12f);}
            else if(kind==2){foreach(var l in lines){Vector3 d=l.GetPosition(1).normalized;l.SetPosition(0,d*(.3f+t*radius));l.SetPosition(1,d*(.65f+t*radius));}}
            else if(kind==3){float angle=Mathf.Atan2(direction.z,direction.x)*Mathf.Rad2Deg;for(int i=0;i<lines.Count;i++)Circle(lines[i],radius*(.75f+.25f*t)-i*.12f,.1f,angle-80+t*35,145);}
            else if(kind==4){
                Circle(lines[0],radius,.12f);Circle(lines[1],radius*.72f,.16f,age*45);
                for(int i=0;i<lines[2].positionCount;i++){float angle=(i*360f/(lines[2].positionCount-1)-age*25)*Mathf.Deg2Rad;float r=radius*(i%2==0?.43f:.23f);lines[2].SetPosition(i,new Vector3(Mathf.Cos(angle)*r,.2f,Mathf.Sin(angle)*r));}
                for(int i=3;i<lines.Count;i++){float a=((i-3)*45+age*25)*Mathf.Deg2Rad;Vector3 p=new Vector3(Mathf.Cos(a)*radius,.12f,Mathf.Sin(a)*radius);lines[i].SetPosition(0,p);lines[i].SetPosition(1,p+Vector3.up*(1.1f+Mathf.Sin(age*3+i)*.4f));}
                fade=Mathf.Min(1,(life-age)*2);tick-=Time.deltaTime;if(tick<=0&&arsenal){tick=.5f;arsenal.FieldTick(origin,radius);}
            }else if(kind==5){
                Circle(lines[0],radius,.12f,age*90);Vector3 head=Vector3.up*(12*(1-t)) + new Vector3(3*(1-t),.3f,0);
                for(int i=1;i<3;i++){lines[i].SetPosition(0,head);lines[i].SetPosition(1,head+new Vector3(1,4,0));}
                for(int i=0;i<17;i++){float angle=i*Mathf.PI/8;lines[3].SetPosition(i,head+new Vector3(Mathf.Cos(angle)*.22f,Mathf.Sin(angle)*.22f,0));}fade=1;
            }
            foreach(var l in lines){Color c=l.startColor;c.a=fade;l.startColor=l.endColor=c;}
            if(age>=life){
                if(kind==5&&arsenal){arsenal.DamageCircle(origin,radius,damage,0);Ring(origin,radius,Fire,.65f);Burst(origin+Vector3.up*.5f,radius,Fire,20);}
                Destroy(gameObject);
            }
        }
    }
}
