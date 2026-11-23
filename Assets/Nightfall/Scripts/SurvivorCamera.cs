using UnityEngine;
namespace Nightfall
{
    public class SurvivorCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0, 12, -16);
        public float followSpeed = 8;
        void OnEnable() { if (target) Snap(); }
        public void Snap() { transform.position = target.position + offset; transform.LookAt(target.position + Vector3.up * .8f); }
        void LateUpdate()
        {
            if (!target) return;
            transform.position = Vector3.Lerp(transform.position, target.position + offset, 1 - Mathf.Exp(-followSpeed * Time.unscaledDeltaTime));
            transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * .8f - transform.position);
        }
    }
}
