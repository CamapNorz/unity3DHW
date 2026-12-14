using UnityEngine;
namespace Nightfall.Lessons
{
    [CreateAssetMenu(menuName="Nightfall/VFX art direction")]
    public sealed class NightfallVfxProfile:ScriptableObject
    {
        public Material blood,sigil,crescent,lance,energy,smoke;
        public Mesh quad,crystal,rock,halo;
        [Range(.1f,2)] public float brightness=1.45f;
        [Range(8,48)] public int maximumEffects=40;
        [Range(8,96)] public int maximumParticlesPerEffect=56;
        public Color bloodColor=new Color(1,.045f,.17f);
        public Color iceColor=new Color(.28f,.58f,1);
        public Color violetColor=new Color(.57f,.15f,1);
        public Color fireColor=new Color(1,.24f,.035f);
    }
}
