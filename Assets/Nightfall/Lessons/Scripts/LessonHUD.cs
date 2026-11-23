using UnityEngine;

namespace Nightfall.Lessons
{
    public class LessonHUD : MonoBehaviour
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
            Styles(); var g = LessonSession.Instance; if (!g || !g.player) return;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1280f,Screen.height/720f,1));
            GUI.Label(new Rect(28,682,800,24),"WASD / ARROWS  Move     ESC  Pause     Auto attack     Kill enemies for EXP / Collect souls to heal",small);
            if (g.Elapsed >= g.duration && (g.State==LessonSession.Phase.Playing)) { GUI.Label(new Rect(470,100,500,26),"FINAL HUNT  /  DEFEAT THE NIGHT LORD",small); }

            if (g.State == LessonSession.Phase.Playing) return;
            Box(new Rect(0,92,1280,580), new Color(.015f,.018f,.04f,.8f));
            Box(new Rect(210,155,860,445),ink);
            if (g.State == LessonSession.Phase.Welcome) {
                GUI.Label(new Rect(260,190,760,70),"NIGHTFALL",title);
                Center("SURVIVE THE LAST FIVE MINUTES OF THE NIGHT",275);
                Center("Move to evade the horde. Your spells fire automatically.",335);
                Center("Defeat foes for EXP. Choose your powers. Defeat the Night Lord.",369);
                if (GUI.Button(new Rect(440,453,400,62),"ENTER THE NIGHT   /   ENTER",button)) g.StartRun();
            } else if (g.State == LessonSession.Phase.Upgrade) {
                GUI.Label(new Rect(260,190,760,70),"CHOOSE YOUR POWER",title);
                Center("Level " + g.Level + "   /   Select one upgrade",270);
                for (int i=0;i<3;i++) {
                    int choice = g.Choices[i];
                    if (GUI.Button(new Rect(240+i*275,340,250,175),(i+1)+"\n\n"+SurvivorGame.UpgradeNames[choice]+"\n\n"+SurvivorGame.UpgradeDescriptions[choice],button)) g.Choose(i);
                }
            } else if (g.State == LessonSession.Phase.Paused) {
                GUI.Label(new Rect(260,225,760,80),"PAUSED",title);
                if (GUI.Button(new Rect(440,360,400,60),"RESUME   /   ESC",button)) g.Resume();
            } else {
                GUI.Label(new Rect(260,205,760,90),g.State == LessonSession.Phase.Victory ? "DAWN HAS COME" : "THE NIGHT CLAIMED YOU",title);
                Center($"Survived {g.Elapsed:0} seconds   /   {g.Kills} kills   /   Level {g.Level}",330);
                if (GUI.Button(new Rect(440,430,400,65),"TRY AGAIN   /   R",button)) g.Restart();
            }
        }
        void Center(string text,float y) { var style = new GUIStyle(label) { alignment=TextAnchor.MiddleCenter }; GUI.Label(new Rect(235,y,810,42),text,style); }
    }
}
