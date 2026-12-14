using DG.Tweening;
using UnityEngine;
namespace Nightfall.Lessons
{
    // Independent, renderer-only prefab: the pooled enemy can immediately be reused.
    public sealed class DeathVisual:MonoBehaviour
    {
        [SerializeField,Min(.01f)] float duration=.3f;
        Sequence animationSequence;
        public static int ActiveCount { get; private set; }
        public static DeathVisual Spawn(DeathVisual prefab,Transform enemy,Transform visualRoot,Transform sourceModel)
        {
            if(!prefab||ActiveCount>=32)return null;
            var ghost=Instantiate(prefab,enemy.position,enemy.rotation);
            ghost.transform.localScale=Vector3.Scale(enemy.lossyScale,visualRoot.localScale);
            if(sourceModel&&ghost.transform.childCount>0)CopyPose(sourceModel,ghost.transform.GetChild(0));
            ghost.Play();return ghost;
        }
        static void CopyPose(Transform source,Transform target)
        {
            target.localPosition=source.localPosition;target.localRotation=source.localRotation;target.localScale=source.localScale;
            for(int i=0;i<Mathf.Min(source.childCount,target.childCount);i++)CopyPose(source.GetChild(i),target.GetChild(i));
        }
        void OnEnable()=>ActiveCount++;
        void OnDisable(){ActiveCount=Mathf.Max(0,ActiveCount-1);animationSequence?.Kill();}
        public void Play(){animationSequence?.Kill();animationSequence=DOTween.Sequence();animationSequence.Join(transform.DOScale(Vector3.zero,duration).SetEase(Ease.InQuad));animationSequence.OnComplete(()=>Destroy(gameObject));}
        void OnDestroy()=>animationSequence?.Kill();
    }
}
