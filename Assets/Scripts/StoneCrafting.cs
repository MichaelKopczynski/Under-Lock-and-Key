using UnityEngine;

public class StoneCrafting : MonoBehaviour
{
    [SerializeField] private GameObject bonePrefab;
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

        if (otherItem.itemId == "bone")
        {
             //only execute with one of the objects
            if (gameObject.GetEntityId() > col.gameObject.GetEntityId())
            {
                Instantiate(sharpenedBonePrefab, transform.position, Quaternion.identity);
                Destroy(col.gameObject);
                //rock does not get destroyed
            }
        }

        if (otherItem.itemId == "rat")
        {
            Instantiate(bonePrefab, transform.position, Quaternion.identity);
            Destroy(col.gameObject);
            Destroy(gameObject);
        }
    }
}
