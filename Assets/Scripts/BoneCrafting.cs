using UnityEngine;

public class BoneCrafting : MonoBehaviour
{
    [SerializeField] private GameObject sharpenedBonePrefab;
    private CraftableItem thisItem;
    void Awake()
    {
        thisItem = GetComponent<CraftableItem>();
    }

    void OnCollisionEnter(Collision col)
    {

        CraftableItem otherItem = col.gameObject.GetComponent<CraftableItem>();

        if (otherItem == null) return;

        if (otherItem.itemId == "stone")
        {
            //TODO: this code is unneccesiary
             //only execute with one of the objects
            if (gameObject.GetEntityId() > col.gameObject.GetEntityId())
            {
                Instantiate(sharpenedBonePrefab, transform.position, Quaternion.identity);
                Destroy(col.gameObject);
                //rock does not get destroyed
            }
        }
    }
}
