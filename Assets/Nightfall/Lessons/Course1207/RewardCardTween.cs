using UnityEngine;
using DG.Tweening;
namespace Nightfall.Lessons
{
    public sealed class RewardCardTween:MonoBehaviour
    {
        Tween tween;
        public bool Animating=>tween!=null&&tween.IsActive();
        void OnEnable(){transform.localScale=new Vector3(.97f,.97f,1);tween=DOTween.To(()=>transform.localScale,value=>transform.localScale=value,Vector3.one,.18f).SetEase(Ease.OutCubic).SetUpdate(true).SetTarget(this);}
        void OnDisable(){if(tween!=null)tween.Kill();tween=null;transform.localScale=Vector3.one;}
        void OnDestroy(){if(tween!=null)tween.Kill();}
    }
}
