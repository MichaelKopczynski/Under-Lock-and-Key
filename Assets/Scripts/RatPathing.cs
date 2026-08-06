using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class RatPathing : MonoBehaviour
{

    private enum RatState { Searching, Fleeing, Hiding }
    [SerializeField] private RatState currentState = RatState.Hiding;

    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Transform playerTrans;
    [SerializeField] private Transform waterTrans;
    [SerializeField] private Transform ratSafeArea;
    [SerializeField] private float searchSpeed = 1.5f;
    [SerializeField] private float fleeSpeed = 4.5f;
    [SerializeField] private float fleeDistance = 3f;
    [SerializeField] private float hideDuration = 3f;

    private float hideTimer;


    void Start()
    {
        BeginHide();
    }
    void Update()
    {
        float distToPlayer = Vector3.Distance(transform.position, playerTrans.position);
        if (distToPlayer < fleeDistance)
        {
            if (currentState != RatState.Fleeing) BeginFlee();
        } else if(currentState == RatState.Fleeing)
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
            {
                BeginHide();
            }
        }

        switch (currentState)
        {
            case RatState.Searching:
                GoToWater();
                break;
            case RatState.Fleeing:
                Flee();
                break;
            case RatState.Hiding:
                Hide();
                break;
        }
    }

    void BeginSearch()
    {
        currentState = RatState.Searching;
        agent.speed = searchSpeed;
    }
    void BeginFlee()
    {
        currentState = RatState.Fleeing;
        agent.speed = fleeSpeed;
        BGMusic.instance.PlaySFX(BGMusic.instance.rat);
    }

    void BeginHide()
    {
        currentState = RatState.Hiding;
        agent.isStopped = true;
        hideTimer = hideDuration;
    }

    void Hide()
    {
        hideTimer -= Time.deltaTime;
        if (hideTimer <= 0f)
        {
            BeginSearch();
        }
    }

    void Flee()
    {
        agent.isStopped = false;
        agent.SetDestination(ratSafeArea.position);
        //Vector3 dirToPlayer = transform.position - playerTrans.position;
        //Vector3 fleePos = transform.position + dirToPlayer.normalized * fleeDistance;
        //if (NavMesh.SamplePosition(fleePos, out NavMeshHit hit, fleeDistance, NavMesh.AllAreas))
        //{
            //agent.SetDestination(hit.position);
        //}
    }

    void GoToWater()
    {
        agent.isStopped = false;
        agent.SetDestination(waterTrans.position);
    }

}
