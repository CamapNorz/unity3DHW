using UnityEngine;
namespace Nightfall.Lessons
{
    public enum PlayerUpgradeType { Health,Damage,MoveSpeed }
    [DisallowMultipleComponent,RequireComponent(typeof(PlayerUnit)),RequireComponent(typeof(PlayerMovement))]
    public sealed class PlayerUpgradeStats:MonoBehaviour
    {
        [SerializeField,Min(0)] float healthDelta=20,damageDelta=2,moveSpeedDelta=.5f;
        PlayerUnit player;PlayerMovement movement;
        public float DamageBonus { get; private set; }
        public float HealthDelta=>healthDelta;
        public float DamageDelta=>damageDelta;
        public float MoveSpeedDelta=>moveSpeedDelta;
        public readonly int[] Ranks=new int[3];
        void Awake(){player=GetComponent<PlayerUnit>();movement=GetComponent<PlayerMovement>();}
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
