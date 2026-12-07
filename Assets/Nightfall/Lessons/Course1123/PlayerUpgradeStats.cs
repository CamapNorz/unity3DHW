using UnityEngine;
namespace Nightfall.Lessons
{
    public enum PlayerUpgradeType { Health,Damage,MoveSpeed }
    [DisallowMultipleComponent,RequireComponent(typeof(PlayerUnit)),RequireComponent(typeof(PlayerMovement))]
    public sealed class PlayerUpgradeStats:MonoBehaviour
    {
        [SerializeField,Min(0)] float healthDelta=20,damageDelta=2,moveSpeedDelta=.5f;
        PlayerUnit player;PlayerMovement movement;
        public PlayerAbilities Abilities { get; private set; }
        public float DamageBonus { get; private set; }
        public float RangeBonus { get; private set; }
        public float AttackIntervalMultiplier { get; private set; }=1;
        public float ProjectileSpeedMultiplier { get; private set; }=1;
        public float ProjectileLifetimeMultiplier { get; private set; }=1;
        [SerializeField] WeaponSlotController weaponSlots;
        public bool CanHeal=>player&&!player.IsDead&&player.CurrentHealth<player.MaxHealth&&!(LessonSession.Instance&&LessonSession.Instance.Director&&LessonSession.Instance.Director.HealingSuppressed);
        public bool CanIncreaseAttackSpeed=>AttackIntervalMultiplier>.01f;
        public bool CanAddWeaponSlot=>weaponSlots&&weaponSlots.CanAddSlot;
        public WeaponSlotController WeaponSlots=>weaponSlots;
        public void IncreaseMaxHealth(float delta){player.SetMaxHealth(player.MaxHealth+Mathf.Max(0,delta));player.Heal(Mathf.Max(0,delta));}
        public void RestoreHealth(float delta)=>player.Heal(Mathf.Max(0,delta));
        public void IncreaseDamage(float delta)=>DamageBonus+=Mathf.Max(0,delta);
        public void IncreaseMoveSpeed(float delta)=>movement.SetMoveSpeed(movement.MoveSpeed+Mathf.Max(0,delta));
        public void IncreaseRange(float delta)=>RangeBonus+=Mathf.Max(0,delta);
        public void IncreaseAttackSpeed(float percent)=>AttackIntervalMultiplier=Mathf.Max(.01f,AttackIntervalMultiplier*(1-Mathf.Clamp(percent,0,99.99f)/100));
        public void IncreaseProjectileSpeed(float percent)=>ProjectileSpeedMultiplier*=1+Mathf.Max(0,percent)/100;
        public void IncreaseProjectileLifetime(float percent)=>ProjectileLifetimeMultiplier*=1+Mathf.Max(0,percent)/100;
        public bool TryAddWeaponSlot()=>weaponSlots&&weaponSlots.TryAddSlot();
        public float HealthDelta=>healthDelta;
        public float DamageDelta=>damageDelta;
        public float MoveSpeedDelta=>moveSpeedDelta;
        public readonly int[] Ranks=new int[3];
        void Awake(){player=GetComponent<PlayerUnit>();Abilities=GetComponent<PlayerAbilities>();movement=GetComponent<PlayerMovement>();if(!weaponSlots)weaponSlots=GetComponentInChildren<WeaponSlotController>(true);}
        public bool Apply(PlayerUpgradeType type)
        {
            if(!player||!movement||player.IsDead||(int)type<0||(int)type>2)return false;
            switch(type){
                case PlayerUpgradeType.Health:player.SetMaxHealth(player.MaxHealth+healthDelta);player.Heal(healthDelta);break;
                case PlayerUpgradeType.Damage:DamageBonus+=damageDelta;break;
                case PlayerUpgradeType.MoveSpeed:movement.SetMoveSpeed(movement.MoveSpeed+moveSpeedDelta);break;
            }
            Ranks[(int)type]++;return true;
        }
    }
}
