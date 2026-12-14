using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
namespace Nightfall.Lessons
{
    public sealed class TitleMenu:MonoBehaviour
    {
        [SerializeField] string gameplayScene="Assets/Nightfall/Lessons/Generated/Nightfall_v13.unity";
        public static TitleMenu Instance { get; private set; }
        public Button StartButton { get; private set; }
        public Button[] DifficultyButtons { get; private set; }
        public HuntDifficulty Selected=>DifficultyDirector.Preferred;
        Font font,heading;Text description;bool loading;
        readonly Color gold=new Color(.82f,.65f,.38f),paper=new Color(.94f,.89f,.8f),muted=new Color(.68f,.62f,.62f);
        void Awake()
        {
            Instance=this;Time.timeScale=1;
            font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft JhengHei","Arial"},24);
            heading=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Times New Roman"},80);
            var canvas=new GameObject("Title canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));canvas.transform.SetParent(transform,false);canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvas.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1280,720);scaler.matchWidthOrHeight=.5f;
            if(!FindAnyObjectByType<EventSystem>())new GameObject("Title input",typeof(EventSystem),typeof(InputSystemUIInputModule));
            var bg=Rect("Background",canvas.transform,0,0,1280,720);bg.gameObject.AddComponent<Image>().color=new Color(.025f,.02f,.042f);
            var panel=Rect("Menu",bg,120,100,1040,520);panel.gameObject.AddComponent<Image>().color=new Color(.065f,.048f,.078f);
            Rect("Blood accent",panel,0,0,6,520).gameObject.AddComponent<Image>().color=new Color(.66f,.12f,.23f);
            Label(panel,52,38,700,28,"THE LAST HUNT · 永夜狩獵",18,gold);
            var title=Label(panel,48,76,590,100,"NIGHTFALL",70,paper);title.font=heading;
            Label(panel,52,182,540,45,"穿越永夜，在黎明前活下來。",23,paper);
            Label(panel,52,233,520,24,"選擇狩獵難度",15,muted);
            DifficultyButtons=new Button[3];for(int i=0;i<3;i++){int n=i;DifficultyButtons[i]=MakeButton(panel,52+i*174,270,166,46,DifficultyDirector.Names[i],()=>Select(n));}
            description=Label(panel,52,336,510,65,"",17,muted);
            StartButton=MakeButton(panel,52,430,330,58,"開始狩獵    Enter",StartGame);StartButton.GetComponent<Image>().color=gold;StartButton.GetComponentInChildren<Text>().color=new Color(.08f,.045f,.065f);
            Rect("Divider",panel,620,45,1,430).gameObject.AddComponent<Image>().color=new Color(.3f,.23f,.28f);
            Label(panel,662,80,330,35,"SURVIVE THE NIGHT",22,gold);
            Label(panel,662,145,325,240,"WASD  移動與閃避\n1 / 2 / 3  固有技能\nEsc  暫停\n\n血月難度：\nTab 開啟戰鬥升級側欄\nZ / X / C 快選強化",19,paper);
            Label(panel,662,429,325,60,"無邊際戰場 · 五分鐘生存\n隨機成長 · 法術組合",16,muted);Select((int)Selected);
        }
        void Select(int index){DifficultyDirector.SetPreferred((HuntDifficulty)index);description.text=DifficultyDirector.Descriptions[index];for(int i=0;i<3;i++)DifficultyButtons[i].GetComponentInChildren<Text>().color=i==index?gold:paper;}
        void Update(){if(Keyboard.current!=null&&Keyboard.current.enterKey.wasPressedThisFrame)StartGame();}
        public void StartGame(){if(loading)return;if(!Application.CanStreamedLevelBeLoaded(gameplayScene)){Debug.LogError("Gameplay scene is not in Build Profiles",this);return;}loading=true;GameFlowController.StartFromTitle=true;Time.timeScale=1;SceneManager.LoadScene(gameplayScene);}
        RectTransform Rect(string name,Transform parent,float x,float y,float w,float h){var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);return r;}
        Text Label(Transform parent,float x,float y,float w,float h,string value,int size,Color color){var t=Rect("Label",parent,x,y,w,h).gameObject.AddComponent<Text>();t.font=font;t.fontSize=size;t.color=color;t.text=value;t.raycastTarget=false;return t;}
        Button MakeButton(Transform parent,float x,float y,float w,float h,string value,UnityEngine.Events.UnityAction action){var r=Rect(value,parent,x,y,w,h);var image=r.gameObject.AddComponent<Image>();image.color=new Color(.15f,.11f,.19f);var b=r.gameObject.AddComponent<Button>();b.targetGraphic=image;b.onClick.AddListener(action);var t=Label(r,0,0,w,h,value,19,paper);t.alignment=TextAnchor.MiddleCenter;return b;}
        void OnDestroy(){if(Instance==this)Instance=null;if(font)Destroy(font);if(heading)Destroy(heading);}
    }
}
