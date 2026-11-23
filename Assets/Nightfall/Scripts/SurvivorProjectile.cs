using UnityEngine;
namespace Nightfall
{
    public class SurvivorProjectile : MonoBehaviour
    {
        public Vector3 direction;
        public float damage, remaining = 1.3f;
        void Update()
        {
            var game = SurvivorGame.Instance;
            if (!game || !game.IsRunning) return;
            Vector3 start = transform.position;
            Vector3 end = start + direction * 22 * Time.deltaTime;
            transform.position = end;
            remaining -= Time.deltaTime;
            for (int i = game.enemies.Count - 1; i >= 0; i--) {
                var e = game.enemies[i];
                if (!e || e.health <= 0) continue;
                Vector3 p = e.transform.position + Vector3.up;
                float t = Mathf.Clamp01(Vector3.Dot(p - start, end - start) / Mathf.Max(.0001f, (end - start).sqrMagnitude));
                if (Vector3.Distance(p, Vector3.Lerp(start, end, t)) < (e.boss ? 1.3f : .65f)) { e.Hit(damage); Destroy(gameObject); return; }
            }
            if (remaining <= 0) Destroy(gameObject);
        }
    }
}
