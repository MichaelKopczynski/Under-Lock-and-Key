using Unity.VisualScripting;
using UnityEngine;

public class RatPathing : MonoBehaviour
{
    [SerializeField] float detectionRange = 5;
    [SerializeField] Transform playerPos;

    private enum RatState
    {
        Searching,
        Running,
        Hiding
    }
    //private RatState state = RatState.Searching;

    private void Update()
    {
        float playerDist = Vector3.Distance(playerPos.position, this.transform.position);

        if (playerDist < detectionRange) {
            //state = RatState.Running;
        }

    }

    
    // nah we just gotta use NavMesh

}
