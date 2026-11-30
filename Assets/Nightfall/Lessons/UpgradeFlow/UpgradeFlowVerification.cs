#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
namespace Nightfall.Lessons
{
    public sealed class UpgradeFlowVerification:MonoBehaviour
    {
        public string OutputFolder="NightfallVerification/V11";
        string report;int errors;LessonSession s;BloodMoonUpgradeFlow flow;
        void Check(bool value,string label)=>File.AppendAllText(report,(value?"PASS ":"FAIL ")+label+"\n");
        void Log(string message,string trace,LogType type){if(type==LogType.Error||type==LogType.Exception){errors++;File.AppendAllText(report,"ERROR "+message+"\n"+trace+"\n");}}
        void OnDestroy(){Application.logMessageReceived-=Log;}
        IEnumerator Key(params Key[] keys){InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(keys));yield return null;yield return null;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());yield return null;}
        IEnumerator Start()
        {
            yield return null;report=OutputFolder+"/UpgradeFlow-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt";File.WriteAllText(report,"Blood Moon banked upgrades, field interface and real Input System checks\n");Application.logMessageReceived+=Log;
            s=LessonSession.Instance;flow=s.UpgradeFlow;s.VerificationRun=true;s.Director.Select(HuntDifficulty.BloodMoon);s.StartRun();s.spawner.enabled=false;s.Arsenal.AutomaticEnabled=false;foreach(var w in s.weapons)w.enabled=false;
            s.player.AddExperience(11);yield return null;var ui=SurvivorInterface.Instance;
            Check(s.PendingRewards==2&&s.State==LessonSession.Phase.Playing&&!flow.IsOpen,"Multiple level gains bank two rewards without changing battle state");
            Check(Time.timeScale==1&&!ui.Overlay.gameObject.activeSelf,"Level-up does not freeze time or show the modal overlay");
            Check(ui.BankedRewardButton.gameObject.activeInHierarchy,"A small pending-reward button replaces automatic popups");
            float elapsed=s.Elapsed;yield return new WaitForSeconds(.2f);Check(s.Elapsed>elapsed,"The survival timer continues while rewards are banked");
            yield return Key(UnityEngine.InputSystem.Key.Tab);Check(flow.IsOpen&&s.Rewards.CanChoose&&Time.timeScale==.35f,"Tab manually opens field choices with optional focus slowdown");
            Check(s.State==LessonSession.Phase.Playing&&!ui.Overlay.gameObject.activeSelf,"Field selection keeps the battle state and center view visible");
            Check(ui.LiveUpgradeButtons.Length==3&&ui.LiveUpgradeButtons.All(b=>b.gameObject.activeInHierarchy),"Three peripheral native choice buttons are visible");
            var panel=ui.LiveUpgradeButtons[0].transform.parent as RectTransform;Check(panel.anchorMin.x==1&&panel.pivot.x==1&&panel.rect.width<=330,"Field choices are anchored at the right edge, not over the player");
            Vector3 position=s.player.transform.position;InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState(UnityEngine.InputSystem.Key.W));yield return new WaitForSecondsRealtime(.3f);InputSystem.QueueStateEvent(Keyboard.current,new KeyboardState());yield return null;
            Check(s.player.transform.position.z>position.z+.1f,"Real WASD input still moves the player while choosing");
            int pending=s.PendingRewards;int casts=s.Arsenal.SkillCasts[0];yield return Key(UnityEngine.InputSystem.Key.Digit1);
            Check(s.PendingRewards==pending&&s.Arsenal.SkillCasts[0]==casts+1,"Digit 1 casts the active skill and does not spend a reward");
            var spells=s.Choices.ToArray();s.SelectRewardCategory(true);var assets=s.Rewards.AssetChoices.ToArray();s.SelectRewardCategory(false);Check(s.Choices.SequenceEqual(spells)&&s.Rewards.AssetChoices.SequenceEqual(assets),"Category changes preserve both prepared offers");
            yield return Key(UnityEngine.InputSystem.Key.Tab);Check(!flow.IsOpen&&s.PendingRewards==pending&&Time.timeScale==1,"Tab safely defers choices without consuming a reward");
            yield return Key(UnityEngine.InputSystem.Key.Tab);Check(flow.IsOpen&&s.Choices.SequenceEqual(spells)&&s.Rewards.AssetChoices.SequenceEqual(assets),"Reopening preserves exact spell and asset choices");
            Check(!flow.FocusActive&&Time.timeScale==1,"Repeated open/close cannot refresh focus during its cooldown");
            pending=s.PendingRewards;int upgrades=s.Upgrades;int lance=s.Arsenal.SkillCasts[1];s.Choices[0]=0;yield return Key(UnityEngine.InputSystem.Key.Z,UnityEngine.InputSystem.Key.Digit2);
            Check(s.PendingRewards==pending-1&&s.Upgrades==upgrades+1&&flow.IsOpen,"Z spends exactly one reward and advances the remaining queue");
            Check(s.Arsenal.SkillCasts[1]==lance+1,"A simultaneous skill key is not swallowed by a Z/X/C choice");
            s.Choices[1]=0;yield return Key(UnityEngine.InputSystem.Key.X);Check(s.PendingRewards==0&&!flow.IsOpen&&Time.timeScale==1,"X selects the second option and final choice closes the panel");
            s.player.AddExperience(s.player.RequiredExperience-s.player.CurrentExperience);yield return null;ui.BankedRewardButton.onClick.Invoke();yield return null;s.Choices[2]=0;yield return Key(UnityEngine.InputSystem.Key.C);
            Check(s.PendingRewards==0&&!flow.IsOpen,"The pending mouse button and C third-option input work");
            s.player.AddExperience(s.player.RequiredExperience-s.player.CurrentExperience);flow.Toggle();s.SelectRewardCategory(true);yield return null;pending=s.PendingRewards;upgrades=s.Upgrades;ui.LiveUpgradeButtons[0].onClick.Invoke();yield return null;
            Check(s.PendingRewards==pending-1&&s.Upgrades==upgrades+1,"Field growth card applies a real ScriptableObject reward");
            s.player.AddExperience(s.player.RequiredExperience-s.player.CurrentExperience);flow.Toggle();pending=s.PendingRewards;s.Pause();yield return null;
            Check(s.State==LessonSession.Phase.Paused&&!flow.IsOpen&&Time.timeScale==0&&s.PendingRewards==pending,"Pause defers field selection and preserves its queue");
            s.Resume();yield return null;Check(!flow.IsOpen&&Time.timeScale==1&&s.PendingRewards==pending,"Resume returns to normal battle without reopening a popup");
            // Isolate focus expiry and exact pre-existing time scale restoration.
            typeof(BloodMoonUpgradeFlow).GetField("nextFocus",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(flow,0f);
            Time.timeScale=.6f;flow.Toggle();Check(Time.timeScale==.35f,"Focus can begin from a non-default battle time scale");
            elapsed=s.Elapsed;yield return new WaitForSecondsRealtime(2.2f);Check(!flow.FocusActive&&Mathf.Approximately(Time.timeScale,.6f)&&flow.IsOpen&&s.Elapsed>elapsed,"Focus expires after two real seconds while battle and selection continue");
            flow.Toggle();Check(Mathf.Approximately(Time.timeScale,.6f),"Deferring restores the exact previous time scale");Time.timeScale=1;
            flow.Toggle();s.Director.Mark(s.player.transform.position,2);yield return new WaitForSeconds(1.55f);
            Check(s.player.CurrentHealth<s.player.MaxHealth&&s.Director.HealingSuppressed,"Telegraphed enemy threats continue and can deal damage during field choices");
            Check(!s.Rewards.Stats.CanHeal,"Blocked healing cannot be offered as an immediately usable reward");
            yield return new WaitForEndOfFrame();ScreenCapture.CaptureScreenshot(OutputFolder+"/BloodMoon-field-choices-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png");yield return null;
            s.player.TakeDamage(99999);yield return null;Check(s.State==LessonSession.Phase.Defeat&&s.PendingRewards==0&&!flow.IsOpen&&Time.timeScale==0,"Death clears field choices without restoring battle speed over the result screen");
            Check(errors==0,"No runtime errors during upgrade-flow checks");File.AppendAllText(report,"COMPLETE\n");
        }
    }
}
#endif
