using System;
using UnityEngine;
namespace Nightfall.Lessons
{
    [DisallowMultipleComponent,DefaultExecutionOrder(-60)]
    public sealed class SurvivalTimer:MonoBehaviour
    {
        [SerializeField] PlayerUnit player;
        [SerializeField] LessonSession session;
        float elapsedSeconds;
        public float ElapsedSeconds=>elapsedSeconds;
        public bool IsRunning { get; private set; }
        public event Action<float> TimerStopped;
        public void Configure(PlayerUnit source,LessonSession run){player=source;session=run;}
        void Start()
        {
            if(!player&&GameManager.Instance)player=GameManager.Instance.GetPlayer();
            if(!player){Debug.LogError("SurvivalTimer requires a player",this);enabled=false;return;}
            player.Died+=OnPlayerDied;elapsedSeconds=0;IsRunning=!session&&!player.IsDead;
        }
        public void BeginRun(){if(player&&!player.IsDead)IsRunning=true;}
        void Update()
        {
            if(!IsRunning)return;
            if(!player||player.IsDead||(GameManager.Instance&&GameManager.Instance.IsGameOver)){StopTimer();return;}
            if(session&&session.State!=LessonSession.Phase.Playing)return;
            elapsedSeconds+=Time.deltaTime;
        }
        void OnPlayerDied(PlayerUnit ignored)=>StopTimer();
        public void StopTimer(){if(!IsRunning)return;IsRunning=false;Debug.Log($"Survival timer stopped at {elapsedSeconds:0.0} seconds",this);TimerStopped?.Invoke(elapsedSeconds);}
        void OnDestroy(){if(player)player.Died-=OnPlayerDied;}
    }
}
