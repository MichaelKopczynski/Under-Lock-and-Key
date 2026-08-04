using UnityEngine;
using UnityEngine.AI;

public class BucketScript : MonoBehaviour
{

    [SerializeField] private Transform waterPlaneTrans;

    //private float startWaterLevel = -0.37f;
    private float maxWaterLevel = 0.12f;

    private void OnParticleCollision(GameObject other)
    {
        print(waterPlaneTrans.position.y);
        if (waterPlaneTrans.localPosition.y <= maxWaterLevel){
            Vector3 newPos = new Vector3(0f, 0.02f,0f);
            waterPlaneTrans.Translate(newPos, Space.Self);
        }
    }
}
