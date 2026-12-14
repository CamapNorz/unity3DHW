using System.Globalization;
using DG.Tweening;
using TMPro;
using UnityEngine;
namespace Nightfall.Lessons
{
    public sealed class DamageNumber:MonoBehaviour
    {
        [SerializeField] TMP_Text label;
        [SerializeField,Min(.01f)] float duration=.65f;
        [SerializeField,Min(0)] float rise=1;
        Sequence animationSequence;Camera viewCamera;
        public static int ActiveCount { get; private set; }
        public float Amount { get; private set; }
        public TMP_Text Label=>label;
        public static DamageNumber Spawn(DamageNumber prefab,Vector3 position,float amount)
        {
            if(!prefab||amount<=0||ActiveCount>=72)return null;
            var number=Instantiate(prefab,position,Quaternion.identity);number.Play(amount);return number;
        }
        void OnEnable()=>ActiveCount++;
        void OnDisable(){ActiveCount=Mathf.Max(0,ActiveCount-1);animationSequence?.Kill();}
        public void Play(float amount)
        {
            if(!label){Debug.LogError("Damage number requires a TMP label",this);Destroy(gameObject);return;}
            Amount=amount;viewCamera=Camera.main;label.text=amount.ToString("0.##",CultureInfo.InvariantCulture);label.alpha=1;
            animationSequence?.Kill();animationSequence=DOTween.Sequence();
            animationSequence.Join(transform.DOMoveY(transform.position.y+rise,duration));
            animationSequence.Join(DOTween.To(()=>label.alpha,value=>label.alpha=value,0,duration));
            animationSequence.OnComplete(()=>Destroy(gameObject));
        }
        void LateUpdate(){if(viewCamera)transform.rotation=viewCamera.transform.rotation;}
        void OnDestroy()=>animationSequence?.Kill();
    }
}
