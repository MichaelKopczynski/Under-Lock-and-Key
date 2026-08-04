using UnityEngine;
using UnityEngine.AI;

public class BucketScript : MonoBehaviour
{

    [SerializeField] private Transform waterPlaneTrans;
    [SerializeField] private ParticleSystem bubblesParticles;
    [SerializeField] private ParticleSystem steamParticles;

    //private float startWaterLevel = -0.37f;
    private float maxWaterLevel = 0.12f;
    private bool cooking = false;
    private float temp = 0;

    void Awake()
    {
        bubblesParticles.Stop();
        steamParticles.Stop();
    }

    private void OnParticleCollision(GameObject other)
    {
        if (waterPlaneTrans.localPosition.y <= maxWaterLevel){
            Vector3 newPos = new Vector3(0f, 0.02f,0f);
            waterPlaneTrans.Translate(newPos, Space.Self);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "PlankDetection")
        {
            PlankScript script = other.GetComponentInParent<PlankScript>();
            if (script.lit) 
            {
                cooking = true;
                bubblesParticles.Play();
                steamParticles.Play();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.name == "PlankDetection")
        {
            cooking = false;
        }
    }

    void Update()
    {
        if (cooking && temp <= 100f)
        {
            temp += 0.01f;
            print(temp);
        }
        if (!cooking && temp > 0f)
        {
            temp -= 0.1f;
            print(temp);
        }
        var bubbles = bubblesParticles.emission;
        bubbles.rateOverTime = (temp-40)/0.6f;
        var steam = steamParticles.emission;
        steam.rateOverTime = (temp-40)/24;
    }

}
