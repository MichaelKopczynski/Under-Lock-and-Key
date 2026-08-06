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

        if (otherItem.itemId == "rat")
        {
            Instantiate(bonePrefab, transform.position, Quaternion.identity);
            BGMusic.instance.PlaySFX(BGMusic.instance.ratdeath);
            Destroy(col.gameObject);
            Destroy(gameObject);
        }
    }
}
