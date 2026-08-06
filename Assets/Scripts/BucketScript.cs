using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class BucketScript : MonoBehaviour
{

    [SerializeField] private MeshRenderer waterPlanRenderer;
    [SerializeField] private Material cookedMaterial;
    [SerializeField] private Transform waterPlaneTrans;
    [SerializeField] private Transform bonePileTrans;
    [SerializeField] private ParticleSystem bubblesParticles;
    [SerializeField] private ParticleSystem steamParticles;

    //private float startWaterLevel = -0.37f;
    private float maxWaterLevel = 0.12f;
    private bool filled = false;
    private bool bones = false;
    private bool cooking = false;
    private bool cooked = false;
    private float temp = 0;

    void Awake()
    {
        bubblesParticles.Stop();
        steamParticles.Stop();
        bonePileTrans.localScale = Vector3.zero;
    }

    private void OnParticleCollision(GameObject other)
    {
        if (waterPlaneTrans.localPosition.y <= maxWaterLevel){
            Vector3 newPos = new Vector3(0f, 0.02f,0f);
            waterPlaneTrans.Translate(newPos, Space.Self);
            if (waterPlaneTrans.localPosition.y <= maxWaterLevel) filled = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!filled || !bones) return;
        if (other.name == "PlankDetection")
        {
            PlankScript script = other.GetComponentInParent<PlankScript>();
            if (script.getLitStatus()) 
            {
                cooking = true;
                bubblesParticles.Play();
                steamParticles.Play();
                BGMusic.instance.PlaySFX(BGMusic.instance.boiling);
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

    void OnCollisionEnter(Collision col)
    {
        CraftableItem otherItem = col.gameObject.GetComponent<CraftableItem>();

        if (otherItem == null) return;

        if (otherItem.itemId == "bone")
        { 
            bones = true;
            BGMusic.instance.PlaySFX(BGMusic.instance.pop);
            Destroy(col.gameObject);
            bonePileTrans.localScale = Vector3.one * 0.75f;
        }
    }

    void Update()
    {
        if (cooking && temp <= 100f)
        {
            temp += 0.01f;
            if(temp <= 100f) cooked = true;
            waterPlanRenderer.material = cookedMaterial;
            print(temp);
            bonePileTrans.localScale = Vector3.one * 0.75f * ((10000-math.square(temp))/10000);
        }
        if (!cooking && temp > 0f)
        {
            temp -= 0.025f;
            print(temp);
        }
        var bubbles = bubblesParticles.emission;
        bubbles.rateOverTime = temp/2 + math.max(0,temp-50);
        var steam = steamParticles.emission;
        steam.rateOverTime = (temp-40)/24;
    }

    public bool isCooked()
    {
        return cooked;
    }

}

