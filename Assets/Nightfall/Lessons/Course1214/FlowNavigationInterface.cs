using UnityEngine;
using UnityEngine.UI;
namespace Nightfall.Lessons
{
    public partial class SurvivorInterface
    {
        public GameObject PausePanel=>pause;
        public GameObject ResultPanel=>result;
        public GameObject UpgradePanel=>upgrade;
        public Text ResultTimeText=>resultTime;
        public Text ResultKillsText=>resultKills;
        public Button PauseReturnToTitleButton { get; private set; }
        public Button ResultReturnToTitleButton { get; private set; }
        public void ConfigureFlowNavigation(GameFlowController flow)
        {
            ((RectTransform)pause.transform).sizeDelta=new Vector2(600,470);
            pause.transform.Find("Hint").GetComponent<RectTransform>().anchoredPosition=new Vector2(36,-414);
            PauseReturnToTitleButton=Button("Return from pause",pause.transform,135,326,330,46,"返回標題",()=>flow.ReturnToTitle());
            var restart=(RectTransform)RestartButton.transform;restart.anchoredPosition=new Vector2(60,-401);restart.sizeDelta=new Vector2(300,58);
            RestartButton.GetComponentInChildren<Text>().rectTransform.sizeDelta=new Vector2(300,58);
            ResultReturnToTitleButton=Button("Return from result",result.transform,400,401,300,58,"返回標題",()=>flow.ReturnToTitle());
        }
    }
}
