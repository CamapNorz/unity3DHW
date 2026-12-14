using UnityEngine;
using UnityEngine.SceneManagement;
namespace Nightfall.Lessons
{
    // Adapter to the established state machine; it does not own a second Escape loop.
    [DisallowMultipleComponent,DefaultExecutionOrder(70)]
    public sealed class GameFlowController:MonoBehaviour
    {
        [SerializeField] string titleScene="Assets/Nightfall/Lessons/Generated/Nightfall_Title_v13.unity";
        LessonSession session;
        public static bool StartFromTitle;
        public bool CanReturnToTitle=>Application.CanStreamedLevelBeLoaded(titleScene);
        public int KillCount=>GameManager.Instance?GameManager.Instance.KillCount:0;
        public float Elapsed=>session.Elapsed;
        void Awake(){session=GetComponent<LessonSession>();}
        void Start(){SurvivorInterface.Instance.ConfigureFlowNavigation(this);if(StartFromTitle){StartFromTitle=false;session.StartRun();}}
        public void Pause()=>session.Pause();
        public void Resume()=>session.Resume();
        public void Restart(){if(session.State==LessonSession.Phase.Paused||session.State==LessonSession.Phase.Defeat||session.State==LessonSession.Phase.Victory)session.Restart();}
        public void ReturnToTitle()
        {
            if(!CanReturnToTitle){Debug.LogError("Title scene is not in Build Profiles",this);return;}
            if(session.State!=LessonSession.Phase.Paused&&session.State!=LessonSession.Phase.Defeat&&session.State!=LessonSession.Phase.Victory)return;
            StartFromTitle=false;Time.timeScale=1;SceneManager.LoadScene(titleScene);
        }
    }
}
