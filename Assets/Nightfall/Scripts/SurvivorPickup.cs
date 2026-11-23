using UnityEngine;
namespace Nightfall
{
    public class SurvivorPickup : MonoBehaviour
    {
        public int value;
        public bool chest;
        void Update()
        {
            var game = SurvivorGame.Instance;
            if (!game || !game.IsRunning) return;
            Vector3 delta = game.player.transform.position + Vector3.up * .35f - transform.position;
            if (!chest) {
                transform.Rotate(0, 90 * Time.deltaTime, 0);
                if (delta.magnitude < game.magnet) transform.position += delta.normalized * Time.deltaTime * 12;
            }
            if (delta.magnitude < (chest ? 1.5f : .8f)) {
                if (chest) { game.player.Heal(35); game.AddExperience(15); game.Toast = "RELIC FOUND  /  +35 HEALTH & +15 XP"; }
                else game.AddExperience(value);
                game.pickups.Remove(this);
                Destroy(gameObject);
            }
        }
    }
}
