using UnityEngine;
namespace Nightfall.Lessons
{
    [DefaultExecutionOrder(30)]
    public class LessonEnemyFeedback:MonoBehaviour
    {
        public bool IsBoss;
        public GameObject[] visuals;
        EnemyUnit unit;
        void Awake(){unit=GetComponent<EnemyUnit>();}
        void OnEnable()
        {
            if(!unit)unit=GetComponent<EnemyUnit>();
            IsBoss=false;transform.Find("VisualRoot").localScale=Vector3.one;
            int stage=LessonSession.Instance?Mathf.Min(3,1+(int)(LessonSession.Instance.Elapsed/40)):1;
            int choice=Random.Range(0,stage);
            if(!GetComponent<EnemyGrowthModule>())unit.SetMaxHealth(30+choice*12,true);
            for(int i=0;i<visuals.Length;i++)visuals[i].SetActive(i==choice);
            GetComponent<EnemyMovementAnimation>().SetAnimator(visuals[choice].GetComponentInChildren<Animator>());
            unit.Died+=OnDied;
        }
        void OnDisable(){if(unit)unit.Died-=OnDied;}
        void OnDied(EnemyUnit enemy){if(LessonSession.Instance)LessonSession.Instance.RegisterKill(transform.position,IsBoss);}
    }
}
