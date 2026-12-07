using UnityEngine;
namespace Nightfall.Lessons
{
    [CreateAssetMenu(menuName="Survivor/Abilities/Moon orbit")]
    public sealed class OrbitAbilityData:SpecialAbilityData
    {
        [SerializeField,Min(1)] int everyShots=4;
        [SerializeField,Min(.5f)] float radius=3;
        [SerializeField,Min(20)] float degreesPerSecond=180;
        [SerializeField,Min(.1f)] float maxLifetime=2.8f;
        public override string Description=>$"每 {everyShots} 發魔彈有一發環繞自身；半徑 {radius:0.#}，最多 {maxLifetime:0.#} 秒";
        public override int Glyph=>5;
        public override bool IsValid=>everyShots>0&&radius>=.5f&&degreesPerSecond>0&&maxLifetime>0;
        public override AbilityRuntime CreateRuntime()=>new Runtime(everyShots,radius,degreesPerSecond,maxLifetime);
        sealed class Runtime:AbilityRuntime
        {
            readonly int every;readonly float radius,speed,life;int shots;AbilityContext context;
            public Runtime(int every,float radius,float speed,float life){this.every=every;this.radius=radius;this.speed=speed;this.life=life;}
            public override void Activate(AbilityContext c){context=c;context.ProjectileSpawned+=Spawned;}
            void Spawned(Projectile shot,float multiplier){if(++shots%every!=0)return;shot.SetLifetime(Mathf.Min(shot.Lifetime,life));shot.SetMovement(new OrbitProjectileMovement(context.Player.transform,radius,speed*multiplier));}
            public override void Deactivate(){if(context!=null)context.ProjectileSpawned-=Spawned;context=null;}
        }
    }
}
