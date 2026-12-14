using DG.Tweening;
using UnityEngine;
namespace Nightfall.Lessons
{
    [DefaultExecutionOrder(40),RequireComponent(typeof(EnemyUnit))]
    public sealed class EnemyHitFeedback:MonoBehaviour
    {
        [SerializeField] DamageNumber damageNumberPrefab;
        [SerializeField] DeathVisual[] deathVisualPrefabs;
        [SerializeField] Vector3 numberOffset=Vector3.up*1.5f;
        [SerializeField,Min(.01f)] float flashDuration=.12f;
        [SerializeField] string colorProperty="_BaseColor";
        EnemyUnit enemy;LessonEnemyFeedback presentation;Transform visualRoot;
        Renderer[] renderers;MaterialPropertyBlock[] original,working;Color[] colors;Tween flash;
        public int FeedbackCount { get; private set; }
        public float LastAmount { get; private set; }
        public bool FlashActive=>flash!=null&&flash.IsActive();
        public DamageNumber LastNumber { get; private set; }
        public DeathVisual LastDeath { get; private set; }
        void Awake(){enemy=GetComponent<EnemyUnit>();presentation=GetComponent<LessonEnemyFeedback>();visualRoot=transform.Find("VisualRoot");}
        void OnEnable(){CaptureColors();enemy.Damaged+=HandleDamage;}
        void OnDisable(){enemy.Damaged-=HandleDamage;ResetFlash();}
        void CaptureColors()
        {
            if(renderers==null){renderers=visualRoot.GetComponentsInChildren<Renderer>(true);original=new MaterialPropertyBlock[renderers.Length];working=new MaterialPropertyBlock[renderers.Length];colors=new Color[renderers.Length];for(int i=0;i<renderers.Length;i++){original[i]=new MaterialPropertyBlock();working[i]=new MaterialPropertyBlock();}}
            for(int i=0;i<renderers.Length;i++){var r=renderers[i];if(!r)continue;r.GetPropertyBlock(original[i]);colors[i]=r.sharedMaterial&&r.sharedMaterial.HasProperty(colorProperty)?r.sharedMaterial.GetColor(colorProperty):Color.white;}
        }
        void SetFlash(float strength)
        {
            for(int i=0;i<renderers.Length;i++){
                var r=renderers[i];if(!r||!r.gameObject.activeInHierarchy||!r.sharedMaterial||!r.sharedMaterial.HasProperty(colorProperty))continue;
                r.GetPropertyBlock(working[i]);working[i].SetColor(colorProperty,Color.Lerp(colors[i],Color.white,strength));r.SetPropertyBlock(working[i]);
            }
        }
        void ResetFlash(){flash?.Kill();flash=null;if(renderers!=null)for(int i=0;i<renderers.Length;i++)if(renderers[i])renderers[i].SetPropertyBlock(original[i]);}
        void HandleDamage(float amount,bool lethal)
        {
            FeedbackCount++;LastAmount=amount;
            float offset=(FeedbackCount%3-1)*.15f;LastNumber=DamageNumber.Spawn(damageNumberPrefab,transform.position+numberOffset+Vector3.right*offset,amount);
            if(lethal){
                if(presentation&&deathVisualPrefabs!=null)for(int i=0;i<presentation.visuals.Length&&i<deathVisualPrefabs.Length;i++)if(presentation.visuals[i].activeSelf){LastDeath=DeathVisual.Spawn(deathVisualPrefabs[i],transform,visualRoot,presentation.visuals[i].transform);break;}
                return;
            }
            ResetFlash();SetFlash(1);float strength=1;
            flash=DOTween.To(()=>strength,value=>{strength=value;SetFlash(value);},0,flashDuration).OnComplete(()=>{ResetFlash();}).SetTarget(this);
        }
    }
}
