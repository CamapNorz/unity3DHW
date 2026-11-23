using UnityEngine;
namespace Nightfall
{
    public class SurvivorEnemy : MonoBehaviour
    {
        public float health, speed, damage;
        public int experience;
        public bool boss;
        float attackTimer;
        void Update()
        {
            var game = SurvivorGame.Instance;
            if (!game || !game.IsRunning) return;
            Vector3 delta = game.player.transform.position - transform.position;
            delta.y = 0;
            if(delta.sqrMagnitude>45*45) {
                float angle=Random.Range(0,Mathf.PI*2);
                transform.position=game.player.transform.position+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*22;
                delta=game.player.transform.position-transform.position;
            }
            if (delta.sqrMagnitude > .7f) {
                Vector3 separation = Vector3.zero;
                // Local separation keeps a swarm legible without physics bodies.
                foreach (var other in game.enemies) {
                    if (other == this || !other) continue;
                    Vector3 d = transform.position - other.transform.position;
                    float sq = d.sqrMagnitude;
                    if (sq > .001f && sq < 1.2f) separation += d.normalized * (1.2f - sq);
                }
                transform.position += (delta.normalized + separation * .6f).normalized * speed * Time.deltaTime;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(delta), Time.deltaTime * 8);
            }
            attackTimer -= Time.deltaTime;
            if (delta.sqrMagnitude < (boss ? 3 : 1.5f) && attackTimer <= 0) { game.player.Damage(damage); attackTimer = 1; }
        }
        public void Hit(float amount)
        {
            if (health <= 0) return;
            health -= amount;
            if (health > 0) return;
            var game = SurvivorGame.Instance;
            game.kills++;
            game.Drop(transform.position, experience);
            game.enemies.Remove(this);
            if (boss) game.End(true);
            Destroy(gameObject);
        }
    }
}
