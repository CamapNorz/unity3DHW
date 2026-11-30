using UnityEngine;
using UnityEngine.UI;

namespace Nightfall.Lessons
{
    public partial class SurvivorInterface
    {
        GameObject liveRewardPanel;
        public Button BankedRewardButton { get; private set; }
        public Button[] LiveUpgradeButtons { get; private set; }
        Text livePending,liveStatus;
        Text[] liveNames,liveDescriptions;
        SurvivorIcon[] liveIcons;
        Button liveBasic,liveSpell;
        int liveRevision=-1,livePendingCount=-1;
        void BuildBloodMoonRewards()
        {
            if(!session.GetComponent<BloodMoonUpgradeFlow>())return;
            welcome.transform.Find("Controls").GetComponent<Text>().text="WASD / 方向鍵　移動\n1 / 2 / 3　固有技能\n血月：Tab 開收升級，Z / X / C 選擇\n其他難度：1 / 2 / 3 選升級\nEsc 暫停，選項也可滑鼠點選";
            BankedRewardButton=Button("Banked rewards",hud.transform,20,220,230,40,"",()=>session.UpgradeFlow.Toggle());
            var panel=Frame("Blood Moon field rewards",Canvas.transform,0,0,330,402,surface);
            Anchor(panel,new Vector2(1,1),new Vector2(-20,-145),new Vector2(1,1));liveRewardPanel=panel.gameObject;
            Label("Field rewards",panel,14,10,220,30,"戰地強化",22,gold,true);
            Button("Defer",panel,264,10,52,28,"Tab",()=>session.UpgradeFlow.Toggle()).GetComponentInChildren<Text>().fontSize=13;
            livePending=Label("Pending",panel,14,43,302,20,"",13,paper);
            liveSpell=Button("Field spells",panel,14,72,145,30,"法術強化",()=>session.SelectRewardCategory(false));
            liveBasic=Button("Field growth",panel,171,72,145,30,"成長獎勵",()=>session.SelectRewardCategory(true));
            liveSpell.GetComponentInChildren<Text>().fontSize=14;liveBasic.GetComponentInChildren<Text>().fontSize=14;
            LiveUpgradeButtons=new Button[3];liveNames=new Text[3];liveDescriptions=new Text[3];liveIcons=new SurvivorIcon[3];
            for(int i=0;i<3;i++){
                int index=i;var b=Button("Field choice "+i,panel,14,116+i*82,302,74,"",()=>session.Choose(index));LiveUpgradeButtons[i]=b;
                liveIcons[i]=Icon(b.transform,0,10,10,22,gold);
                liveNames[i]=Label("Choice title",b.transform,43,7,247,24,"",16,paper,true);
                liveDescriptions[i]=Label("Choice detail",b.transform,12,35,278,34,"",12,muted);
            }
            liveStatus=Label("Field controls",panel,14,365,302,30,"",12,paper);
            liveRewardPanel.SetActive(false);BankedRewardButton.gameObject.SetActive(false);
        }
        void UpdateBloodMoonRewards()
        {
            if(!liveRewardPanel)return;
            bool live=session.LiveUpgrades&&session.State==LessonSession.Phase.Playing;
            BankedRewardButton.gameObject.SetActive(live&&session.PendingRewards>0);
            BankedRewardButton.GetComponentInChildren<Text>().text=$"待選強化 {session.PendingRewards} · Tab";
            bool open=live&&session.UpgradeFlow.IsOpen;liveRewardPanel.SetActive(open);
            if(!open)return;
            livePending.text=$"Lv.{session.Level} · 累積 {session.PendingRewards} 次，選一項消耗一次";
            liveStatus.text=session.UpgradeFlow.FocusActive?"短暫緩速中 · WASD 仍可走位\nZ / X / C 選擇 · Tab 收起":"戰鬥持續 · 1 / 2 / 3 仍為技能\nZ / X / C 選擇 · Tab 收起";
            if(liveRevision==session.ChoiceRevision&&livePendingCount==session.PendingRewards)return;
            liveRevision=session.ChoiceRevision;livePendingCount=session.PendingRewards;
            liveBasic.interactable=!session.BasicRewardsSelected;liveSpell.interactable=session.BasicRewardsSelected;
            string[] keys={"Z","X","C"};
            for(int i=0;i<3;i++){
                bool assets=session.BasicRewardsSelected&&session.Rewards.UsesRewardAssets;
                bool valid=!assets||i<session.Rewards.AssetChoices.Count;LiveUpgradeButtons[i].gameObject.SetActive(valid);if(!valid)continue;
                if(assets){var r=session.Rewards.AssetChoices[i];liveNames[i].text=keys[i]+"  "+r.Title;liveDescriptions[i].text=r.Description;liveIcons[i].symbol=r.Glyph;}
                else{int id=session.Choices[i];liveNames[i].text=keys[i]+"  "+Names[id];liveDescriptions[i].text=Descriptions[id];liveIcons[i].symbol=UpgradeSymbol(id);}
                liveIcons[i].SetVerticesDirty();
            }
        }
    }
}
