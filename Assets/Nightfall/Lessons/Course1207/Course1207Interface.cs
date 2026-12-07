using UnityEngine;
using UnityEngine.UI;
namespace Nightfall.Lessons
{
    public sealed class Course1207Interface:MonoBehaviour
    {
        Text owned;PlayerAbilities abilities;
        void Start()
        {
            var ui=SurvivorInterface.Instance;if(!ui)return;
            abilities=GetComponent<LessonSession>().player.GetComponent<PlayerAbilities>();
            foreach(var label in ui.Canvas.GetComponentsInChildren<Text>(true))if(label.text=="成長獎勵")label.text="成長與能力";
            foreach(var b in ui.UpgradeButtons)if(b&&!b.GetComponent<RewardCardTween>())b.gameObject.AddComponent<RewardCardTween>();
            if(ui.LiveUpgradeButtons!=null)foreach(var b in ui.LiveUpgradeButtons)if(b&&!b.GetComponent<RewardCardTween>())b.gameObject.AddComponent<RewardCardTween>();
            var root=new GameObject("Acquired special abilities",typeof(RectTransform),typeof(Text));root.transform.SetParent(ui.Canvas.transform,false);owned=root.GetComponent<Text>();
            owned.font=ui.Canvas.GetComponentInChildren<Text>(true).font;owned.fontSize=13;owned.color=new Color(.78f,.63f,1);owned.raycastTarget=false;
            var rect=owned.rectTransform;rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(0,1);rect.anchoredPosition=new Vector2(20,-270);rect.sizeDelta=new Vector2(300,70);
        }
        void Update(){if(!owned||!abilities)return;string text="";foreach(var a in abilities.Acquired)text+=(text.Length>0?"\n":"特殊能力\n")+a.Title;owned.text=text;owned.enabled=LessonSession.Instance&&LessonSession.Instance.State==LessonSession.Phase.Playing;}
        void OnDestroy(){if(owned)Destroy(owned.gameObject);}
    }
}
