using UnityEngine;
namespace Nightfall.Lessons
{
    [DisallowMultipleComponent,DefaultExecutionOrder(40)]
    [RequireComponent(typeof(EnemyUnit)),RequireComponent(typeof(EnemyStatus))]
    [RequireComponent(typeof(EnemyAttackModule)),RequireComponent(typeof(EnemyMovement))]
    public sealed class EnemyGrowthModule:MonoBehaviour
    {
        [SerializeField,Min(0)] float healthDelta=5,damageDelta=1,moveSpeedDelta=.2f;
        EnemyUnit unit;EnemyAttackModule attack;EnemyMovement movement;PlayerUnit player;
        float baseHealth,baseDamage,baseSpeed,bossHealthOffset;
        public int AppliedLevel { get; private set; }=-1;
        public float HealthDelta=>healthDelta;
        public float DamageDelta=>damageDelta;
        public float MoveSpeedDelta=>moveSpeedDelta;
        public float BaseHealth=>baseHealth;
        public float BaseDamage=>baseDamage;
        public float BaseSpeed=>baseSpeed;
        void Awake(){unit=GetComponent<EnemyUnit>();attack=GetComponent<EnemyAttackModule>();movement=GetComponent<EnemyMovement>();baseHealth=unit.MaxHealth;baseDamage=attack.ContactDamage;baseSpeed=movement.MoveSpeed;}
        void OnEnable(){player=GameManager.Instance?GameManager.Instance.GetPlayer():null;if(player)ApplyLevel(player.Level);}
        void Update(){if(!player)player=GameManager.Instance?GameManager.Instance.GetPlayer():null;if(player&&player.Level!=AppliedLevel)ApplyLevel(player.Level);}
        void OnDisable(){player=null;AppliedLevel=-1;bossHealthOffset=0;}
        void ApplyLevel(int level)
        {
            int upgrades=Mathf.Max(0,level-1),cycles=upgrades/3,remainder=upgrades%3;
            unit.SetMaxHealth(baseHealth+bossHealthOffset+(cycles+(remainder>=1?1:0))*healthDelta,false);
            attack.SetContactDamage(baseDamage+(cycles+(remainder>=2?1:0))*damageDelta);
            movement.SetMoveSpeed(baseSpeed+cycles*moveSpeedDelta);AppliedLevel=level;
        }
        public void PromoteBoss(float maximumHealth){bossHealthOffset+=maximumHealth-unit.MaxHealth;ApplyLevel(player?player.Level:1);}
    }
}
