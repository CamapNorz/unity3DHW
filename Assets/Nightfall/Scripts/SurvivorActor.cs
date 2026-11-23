using UnityEngine;
using UnityEngine.InputSystem;

namespace Nightfall
{
    public class SurvivorActor : MonoBehaviour
    {
        public float health = 100, maxHealth = 100, speed = 6;
        public Vector2 testInput;
        public bool useTestInput;
        float invulnerability;
        SurvivorAnimation animationPlayer;
        public Vector2 ReadInput()
        {
            if (useTestInput) return testInput;
            var k = Keyboard.current;
            Vector2 v = Vector2.zero;
            if (k != null) {
                v.x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0);
                v.y = (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0);
            }
            if (Gamepad.current != null) v += Gamepad.current.leftStick.ReadValue();
            return Vector2.ClampMagnitude(v, 1);
        }
        void OnEnable() { animationPlayer = GetComponentInChildren<SurvivorAnimation>(); }
        void Update()
        {
            var game = SurvivorGame.Instance;
            if (!game || !game.IsRunning) return;
            invulnerability -= Time.deltaTime;
            Vector2 v = ReadInput();
            Vector3 motion = new Vector3(v.x, 0, v.y);
            transform.position += motion * speed * Time.deltaTime;
            if (motion.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(motion), Time.deltaTime * 14);
            if (!animationPlayer) animationPlayer = GetComponentInChildren<SurvivorAnimation>();
            if (animationPlayer) animationPlayer.SetMoving(motion.sqrMagnitude > .01f, speed);
        }
        public void Damage(float amount)
        {
            if (!SurvivorGame.Instance.IsRunning || invulnerability > 0) return;
            health = Mathf.Max(0, health - amount);
            invulnerability = .6f;
            SurvivorGame.Instance.Flash = .2f;
            if (health <= 0) SurvivorGame.Instance.End(false);
        }
        public void Heal(float value) { health = Mathf.Min(maxHealth, health + value); }
    }
}
