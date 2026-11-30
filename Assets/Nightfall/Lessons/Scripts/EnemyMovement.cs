using UnityEngine;
using System.Collections.Generic;

namespace Nightfall.Lessons
{
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(EnemyUnit))]
public sealed class EnemyMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)]
    private float moveSpeed = 3f;
    public float MoveSpeed=>moveSpeed;
    public void SetMoveSpeed(float value)=>moveSpeed=Mathf.Max(0,value);

    [SerializeField, Min(0f)]
    private float stopDistance = 0.5f;

    [Header("Rotation")]
    [SerializeField]
    private bool rotateTowardTarget = true;

    [SerializeField, Min(0f)]
    private float rotationSpeed = 10f;

    private TacticalEnemy tactic;
    private Rigidbody enemyRigidbody;
    private EnemyUnit enemyUnit;
    private PlayerUnit playerUnit;
    readonly List<Vector3> route=new List<Vector3>();
    readonly Collider[] neighbors=new Collider[12];
    static readonly float[] AvoidAngles={-35f,35f,-70f,70f,-110f,110f};
    int routeIndex, routeRevision=-1;
    Vector3 routeTarget, progressPosition;
    float nextRouteTime, progressAt;
    public int RepathCount { get; private set; }
    bool contactPrepared;
    float slowedUntil,slowMultiplier=1;
    public float SpeedMultiplier => Time.time<slowedUntil?slowMultiplier:1;
    public void ApplySlow(float multiplier,float duration){slowMultiplier=Mathf.Clamp(multiplier,.15f,1);slowedUntil=Mathf.Max(slowedUntil,Time.time+duration);}

    private void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody>();
        tactic=GetComponent<TacticalEnemy>();
        enemyUnit = GetComponent<EnemyUnit>();

        if (enemyRigidbody == null)
        {
            Debug.LogError(
                "EnemyMovement 初始化失敗，找不到 Rigidbody。",
                this);

            enabled = false;
            return;
        }

        if (enemyUnit == null)
        {
            Debug.LogError(
                "EnemyMovement 初始化失敗，找不到 EnemyUnit。",
                this);

            enabled = false;
        }
    }

    private void OnEnable()
    {
        route.Clear();routeIndex=0;routeRevision=-1;
        slowedUntil=0;slowMultiplier=1;
        nextRouteTime=Time.time+Mathf.Abs(GetHashCode()%17)*.023f;
        progressPosition=transform.position;progressAt=Time.time+.8f;
        if (GameManager.Instance != null)
        {
            RegisterToGameManager();
        }
    }

    private void Start()
    {
        ResolvePlayer();
        RegisterToGameManager();
    }

    private void OnDisable()
    {
        UnregisterFromGameManager();
    }

    private void FixedUpdate()
    {
        if (playerUnit == null)
        {
            ResolvePlayer();

            if (playerUnit == null)
            {
                StopHorizontalMovement();
                return;
            }
        }

        if (playerUnit.IsDead)
        {
            StopHorizontalMovement();
            return;
        }

        if(tactic&&tactic.TryDrive(out var tacticalVelocity)){
            enemyRigidbody.linearVelocity=new Vector3(tacticalVelocity.x,enemyRigidbody.linearVelocity.y,tacticalVelocity.z);
            if(tacticalVelocity.sqrMagnitude>.01f)RotateTowardDirection(tacticalVelocity);
            return;
        }
        MoveTowardPlayer();
    }

    private void ResolvePlayer()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError(
                "EnemyMovement 無法取得玩家，場景中不存在 GameManager。",
                this);

            playerUnit = null;
            return;
        }

        playerUnit = GameManager.Instance.GetPlayer();

        if (playerUnit != null)
        {
            return;
        }

        Debug.LogError(
            "EnemyMovement 無法取得玩家，GameManager 尚未設定 PlayerUnit。",
            this);
    }

    private void RegisterToGameManager()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError(
                "EnemyMovement 無法註冊 EnemyUnit，場景中不存在 GameManager。",
                this);

            return;
        }

        if (enemyUnit == null)
        {
            return;
        }

        GameManager.Instance.RegisterEnemy(enemyUnit);
    }

    private void UnregisterFromGameManager()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        if (enemyUnit == null)
        {
            return;
        }

        GameManager.Instance.UnregisterEnemy(enemyUnit);
    }

    private void MoveTowardPlayer()
    {
        Vector3 direction =
            playerUnit.Transform.position - transform.position;

        direction.y = 0f;

        float stopDistanceSqr =
            stopDistance * stopDistance;

        if (direction.sqrMagnitude <= stopDistanceSqr)
        {
            StopHorizontalMovement();
            return;
        }

        if(moveSpeed<=0){StopHorizontalMovement();return;}
        Vector3 normalizedDirection = NavigationDirection(direction);

        Vector3 currentVelocity =
            enemyRigidbody.linearVelocity;

        enemyRigidbody.linearVelocity = new Vector3(
            normalizedDirection.x * moveSpeed * SpeedMultiplier,
            currentVelocity.y,
            normalizedDirection.z * moveSpeed * SpeedMultiplier);

        if (rotateTowardTarget)
        {
            RotateTowardDirection(normalizedDirection);
        }
    }

    Vector3 NavigationDirection(Vector3 toPlayer)
    {
        var navigation=ObstacleNavigation.Instance;
        if(!navigation)return toPlayer.normalized;
        if(!contactPrepared){foreach(var body in GetComponentsInChildren<Collider>())navigation.PrepareBody(body);contactPrepared=true;}
        Vector3 position=enemyRigidbody.position,target=playerUnit.transform.position;
        if(navigation.Clear(position,target)){route.Clear();routeIndex=0;return toPlayer.normalized;}
        bool stuck=false;
        if(Time.time>=progressAt){
            stuck=(position-progressPosition).sqrMagnitude<.06f&&toPlayer.sqrMagnitude>2.25f;
            progressPosition=position;progressAt=Time.time+.8f;
        }
        if(Time.time>=nextRouteTime&&(route.Count==0||routeIndex>=route.Count||routeRevision!=navigation.Revision||(target-routeTarget).sqrMagnitude>1.44f||stuck)){
            navigation.FindPath(position,target,route);routeIndex=0;routeTarget=target;routeRevision=navigation.Revision;RepathCount++;
            nextRouteTime=Time.time+.45f+Mathf.Abs(GetHashCode()%11)*.017f;
        }
        while(routeIndex<route.Count&&(route[routeIndex]-position).sqrMagnitude<.3f*.3f)routeIndex++;
        // A crowd may push a body past a corner: follow the next visible segment.
        while(routeIndex+1<route.Count&&navigation.Clear(position,route[routeIndex+1]))routeIndex++;
        Vector3 direction=routeIndex<route.Count?route[routeIndex]-position:toPlayer;
        direction.y=0;direction.Normalize();
        // A short swept probe also catches newly streamed obstacles before the
        // shared grid refresh, and prevents cutting convex corners.
        if(!navigation.Clear(position,position+direction*.65f,.4f)){
            float best=float.NegativeInfinity;Vector3 bestDirection=Vector3.zero;
            foreach(float angle in AvoidAngles){
                Vector3 candidate=Quaternion.Euler(0,angle,0)*direction;
                if(!navigation.Clear(position,position+candidate*.8f,.4f))continue;
                float score=Vector3.Dot(candidate,direction);if(score>best){best=score;bestDirection=candidate;}
            }
            direction=bestDirection;if(stuck)nextRouteTime=0;
        }
        // Light separation reduces queues behind a corner; only blend when
        // the resulting step is clear of solid scenery.
        Vector3 separation=Vector3.zero;
        int count=Physics.OverlapSphereNonAlloc(position+Vector3.up*.7f,.9f,neighbors);
        for(int i=0;i<count;i++){
            var other=neighbors[i].attachedRigidbody;
            if(!other||other==enemyRigidbody||!other.TryGetComponent<EnemyUnit>(out _))continue;
            Vector3 away=position-other.position;away.y=0;float d=away.magnitude;
            if(d>.01f)separation+=away/d*(1-Mathf.Clamp01(d/.9f));
        }
        Vector3 blended=(direction+separation*.35f).normalized;
        if(navigation.Clear(position,position+blended*.7f,.4f))direction=blended;
        return direction;
    }

    private void RotateTowardDirection(Vector3 direction)
    {
        if (direction.sqrMagnitude <= Mathf.Epsilon)
        {
            return;
        }

        Quaternion targetRotation =
            Quaternion.LookRotation(
                direction,
                Vector3.up);

        Quaternion newRotation =
            Quaternion.Slerp(
                enemyRigidbody.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime);

        enemyRigidbody.MoveRotation(newRotation);
    }

    private void StopHorizontalMovement()
    {
        Vector3 currentVelocity =
            enemyRigidbody.linearVelocity;

        enemyRigidbody.linearVelocity = new Vector3(
            0f,
            currentVelocity.y,
            0f);
    }
}
}
