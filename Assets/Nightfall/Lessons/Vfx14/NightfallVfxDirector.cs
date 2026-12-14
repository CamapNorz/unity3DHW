using System.Collections.Generic;
using UnityEngine;
namespace Nightfall.Lessons
{
    // Scene-scoped pool. V13 and earlier scenes retain their original effects.
    [DefaultExecutionOrder(-45)]
    public sealed class NightfallVfxDirector:MonoBehaviour
    {
        public static NightfallVfxDirector Instance { get; private set; }
        public NightfallVfxProfile profile;
        readonly List<NightfallLayeredEffect> effects=new List<NightfallLayeredEffect>();
        public int CreatedCount=>effects.Count;
        public int ActiveCount { get{int count=0;foreach(var e in effects)if(e&&e.gameObject.activeSelf)count++;return count;} }
        Light accent;float accentTime;
        public int DroppedCosmetics { get; private set; }
        public static bool Ready=>Instance&&Instance.profile;
        void Awake(){Instance=this;}
        void OnDestroy(){if(Instance==this)Instance=null;}
        public NightfallLayeredEffect Play(NightfallLayeredEffect.Style style,Vector3 position,float radius,Color color,float duration,Vector3 vector=default)
        {
            NightfallLayeredEffect effect=null;
            foreach(var item in effects)if(item&&!item.gameObject.activeSelf&&item.Kind==style){effect=item;break;}
            if(!effect){
                if(effects.Count>=profile.maximumEffects){
                    // Retire the oldest short cosmetic first. Damage controllers live separately.
                    foreach(var item in effects)if(item&&item.gameObject.activeSelf&&!item.Persistent){item.Release();break;}
                    foreach(var item in effects)if(item&&!item.gameObject.activeSelf){effect=item;break;}
                    if(!effect){DroppedCosmetics++;return null;}
                }else{var go=new GameObject("Layered "+style);go.transform.SetParent(transform,false);effect=go.AddComponent<NightfallLayeredEffect>();effects.Add(effect);}
            }
            effect.Configure(profile,style,position,radius,color,duration,vector);
            if(style==NightfallLayeredEffect.Style.Wave||style==NightfallLayeredEffect.Style.Beam||style==NightfallLayeredEffect.Style.Impact){
                if(!accent){var lightObject=new GameObject("Shared spell flash");lightObject.transform.SetParent(transform,false);accent=lightObject.AddComponent<Light>();accent.type=LightType.Point;accent.shadows=LightShadows.None;}
                accent.transform.position=position+Vector3.up*1.6f;accent.color=color;accent.range=Mathf.Min(10,radius*1.5f+3);accentTime=.22f;
            }
            return effect;
        }
        public static NightfallLayeredEffect Emit(NightfallLayeredEffect.Style style,Vector3 p,float radius,Color color,float duration,Vector3 vector=default)=>Ready?Instance.Play(style,p,radius,color,duration,vector):null;
        void LateUpdate(){UpdateWardVisuals();if(accent&&Time.timeScale>0){accentTime=Mathf.Max(0,accentTime-Time.deltaTime);accent.intensity=2.2f*accentTime/.22f;accent.enabled=accentTime>0;}}
        readonly List<Renderer> oldBlades=new List<Renderer>();Transform ward;float wardPulse;
        void UpdateWardVisuals()
        {
            var s=LessonSession.Instance;if(!s||s.WardLevel==0||Time.timeScale==0)return;
            if(!ward){var root=GameObject.Find("Blood ward");if(root){ward=root.transform;oldBlades.AddRange(root.GetComponentsInChildren<Renderer>());foreach(var r in oldBlades)r.enabled=false;}}
            wardPulse-=Time.deltaTime;if(ward&&wardPulse<=0){wardPulse=.22f;Emit(NightfallLayeredEffect.Style.Orbit,s.player.transform.position+Vector3.up,2.6f,profile.bloodColor,.48f,Vector3.forward);}
        }
    }
}
