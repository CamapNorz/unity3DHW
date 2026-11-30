using UnityEngine;
using UnityEngine.UI;
namespace Nightfall.Lessons
{
    [DisallowMultipleComponent,RequireComponent(typeof(Button))]
    public sealed class UpgradeRewardCard:MonoBehaviour
    {
        [SerializeField] Image iconImage;
        [SerializeField] Text effortText;
        [SerializeField] SurvivorIcon fallback;
        public Button ChoiceButton=>GetComponent<Button>();
        public bool IsConfigured=>ChoiceButton&&iconImage&&effortText;
        public Image IconImage=>iconImage;
        public Text EffortText=>effortText;
        public void Configure(Image image,Text text,SurvivorIcon glyph){iconImage=image;effortText=text;fallback=glyph;}
        public void Bind(UpgradeReward reward)
        {
            if(!IsConfigured){Debug.LogError("Reward card requires Button, Img_Icon and Text_Effort",this);return;}
            iconImage.sprite=reward?reward.Icon:null;iconImage.enabled=iconImage.sprite;
            if(fallback){fallback.enabled=reward&&!reward.Icon;if(reward){fallback.symbol=reward.Glyph;fallback.SetVerticesDirty();}}
            effortText.text=reward?$"{reward.Title}\n{reward.Description}":string.Empty;
            ChoiceButton.interactable=reward;
        }
    }
}
