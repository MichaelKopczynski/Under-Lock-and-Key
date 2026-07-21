using UnityEngine;

public class RopeCrafting : MonoBehaviour
{
    [SerializeField] private GameObject grapplePrefab;
    private CraftableItem thisItem;
    void Awake()
    {
        thisItem = GetComponent<CraftableItem>();
    }

    void OnCollisionEnter(Collision col)
    {

        CraftableItem otherItem = col.gameObject.GetComponent<CraftableItem>();

        if (otherItem == null) return;
        string that = otherItem.itemId;
        print(that);
        print(that == "sharpened bone");

        if (otherItem.itemId == "sharpened bone")
        {
                Instantiate(grapplePrefab, transform.position, Quaternion.identity);
                Destroy(col.gameObject);
                Destroy(gameObject);
        }
    }
}
