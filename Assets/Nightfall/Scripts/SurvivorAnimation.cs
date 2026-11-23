using UnityEngine;

namespace Nightfall
{
    public class SurvivorAnimation : MonoBehaviour
    {
        public AnimationClip movementClip, idleClip;
        Animation playback;
        bool moving, initialized;
        public bool IsMoving => moving;
        public bool MovementPlaying => playback && playback.IsPlaying("move");
        void OnEnable() { Initialize(); }
        void Initialize()
        {
            playback = GetComponent<Animation>();
            if (!playback) playback = gameObject.AddComponent<Animation>();
            // Animation state aliases are runtime data, and must be registered again
            // after a prefab is loaded; AddClip aliases are not saved in the prefab.
            if (movementClip) playback.AddClip(movementClip, "move");
            if (idleClip) playback.AddClip(idleClip, "idle");
            playback.cullingType = AnimationCullingType.AlwaysAnimate;
            initialized = true;
            moving = idleClip == null;
            playback.Stop();
            if (moving && movementClip) playback.Play("move");
            else if (idleClip) playback.Play("idle");
        }
        public void SetMoving(bool value, float speed)
        {
            if (!initialized) Initialize();
            if (movementClip) playback["move"].speed = Mathf.Clamp(speed / 6f, .65f, 1.7f);
            string state = value ? "move" : "idle";
            if (moving != value || !playback.IsPlaying(state)) {
                moving = value;
                if (playback.GetClip(state)) playback.CrossFade(state, .16f);
            }
        }
    }
}
