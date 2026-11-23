using UnityEngine;

namespace Nightfall
{
    public class SurvivorHUD : MonoBehaviour
    {
        GUIStyle title, label, small, button;
        readonly Color ink = new Color(.035f,.045f,.08f,.96f), pale = new Color(.86f,.85f,.92f), red = new Color(.82f,.19f,.31f), violet = new Color(.5f,.35f,.95f);
        void Styles()
        {
            if (title != null) return;
            title = new GUIStyle(GUI.skin.label) { fontSize = 46, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            title.normal.textColor = pale;
            label = new GUIStyle(GUI.skin.label) { fontSize = 20, alignment = TextAnchor.MiddleLeft }; label.normal.textColor = pale;
            small = new GUIStyle(label) { fontSize = 14 };
            button = new GUIStyle(GUI.skin.button) { fontSize = 19, fontStyle = FontStyle.Bold, wordWrap = true };
        }
        void Box(Rect r, Color c) { GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white; }
        void OnGUI()
        {
            Styles(); var g = SurvivorGame.Instance; if (!g || !g.player) return;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1280f,Screen.height/720f,1));
            Box(new Rect(0,0,1280,92),ink);
            GUI.Label(new Rect(28,13,280,30),"N I G H T F A L L",label);
            Box(new Rect(28,52,260,14),new Color(.2f,.14f,.2f)); Box(new Rect(28,52,260*g.player.health/g.player.maxHealth,14),red);
            GUI.Label(new Rect(302,45,170,24),$"HP {g.player.health:0} / {g.player.maxHealth:0}",small);
            GUI.Label(new Rect(525,20,250,40),$"{Mathf.FloorToInt(g.elapsed/60):00}:{Mathf.FloorToInt(g.elapsed%60):00}  /  05:00",label);
            GUI.Label(new Rect(952,16,280,28),$"LEVEL {g.level}      KILLS {g.kills}",label);
            Box(new Rect(952,53,275,10),new Color(.15f,.13f,.25f)); Box(new Rect(952,53,275f*g.xp/g.RequiredXP,10),violet);
            GUI.Label(new Rect(28,682,800,24),"WASD / ARROWS  Move     ESC  Pause     Auto attack     Collect souls to grow stronger",small);
            if (g.elapsed >= g.duration && g.IsRunning) { GUI.Label(new Rect(470,100,500,26),"FINAL HUNT  /  DEFEAT THE NIGHT LORD",small); }
            if (g.Flash > 0) Box(new Rect(0,0,1280,720),new Color(.8f,0,.1f,.12f));
            if (g.phase == SurvivorGame.Phase.Running) return;
            Box(new Rect(0,92,1280,580), new Color(.015f,.018f,.04f,.8f));
            Box(new Rect(210,155,860,445),ink);
            if (g.phase == SurvivorGame.Phase.Welcome) {
                GUI.Label(new Rect(260,190,760,70),"NIGHTFALL",title);
                Center("SURVIVE THE LAST FIVE MINUTES OF THE NIGHT",275);
                Center("Move to evade the horde. Your spells fire automatically.",335);
                Center("Collect souls. Choose your powers. Defeat the Night Lord.",369);
                if (GUI.Button(new Rect(440,453,400,62),"ENTER THE NIGHT   /   ENTER",button)) g.StartRun();
            } else if (g.phase == SurvivorGame.Phase.Upgrade) {
                GUI.Label(new Rect(260,190,760,70),"CHOOSE YOUR POWER",title);
                Center("Level " + g.level + "   /   Select one upgrade",270);
                for (int i=0;i<3;i++) {
                    int choice = g.choices[i];
                    if (GUI.Button(new Rect(240+i*275,340,250,175),(i+1)+"\n\n"+SurvivorGame.UpgradeNames[choice]+"\n\n"+SurvivorGame.UpgradeDescriptions[choice],button)) g.Choose(i);
                }
            } else if (g.phase == SurvivorGame.Phase.Paused) {
                GUI.Label(new Rect(260,225,760,80),"PAUSED",title);
                if (GUI.Button(new Rect(440,360,400,60),"RESUME   /   ESC",button)) g.TogglePause();
            } else {
                GUI.Label(new Rect(260,205,760,90),g.phase == SurvivorGame.Phase.Won ? "DAWN HAS COME" : "THE NIGHT CLAIMED YOU",title);
                Center($"Survived {g.elapsed:0} seconds   /   {g.kills} kills   /   Level {g.level}",330);
                if (GUI.Button(new Rect(440,430,400,65),"TRY AGAIN   /   R",button)) g.Restart();
            }
        }
        void Center(string text,float y) { var style = new GUIStyle(label) { alignment=TextAnchor.MiddleCenter }; GUI.Label(new Rect(235,y,810,42),text,style); }
    }
}
