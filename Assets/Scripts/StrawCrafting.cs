using UnityEditor;
using UnityEngine;

public class StrawCrafting : MonoBehaviour
{
    [SerializeField] private GameObject twinePrefab;
    private CraftableItem thisItem;
    void Awake()
    {
        thisItem = GetComponent<CraftableItem>();
    }
    
    void OnCollisionEnter(Collision col)
    {

        CraftableItem otherItem = col.gameObject.GetComponent<CraftableItem>();

        if (otherItem == null) return;

        if (thisItem.itemId == otherItem.itemId)
        {
             //only execute with one of the objects
            if (gameObject.GetEntityId() > col.gameObject.GetEntityId())
            {
                Instantiate(twinePrefab, transform.position, Quaternion.identity);
                Destroy(col.gameObject);
                Destroy(gameObject);
            }
        }
    }
}
