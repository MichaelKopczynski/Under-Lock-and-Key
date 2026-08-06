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

        if (otherItem.itemId == "sharpened bone")
        {
                Instantiate(grapplePrefab, transform.position, Quaternion.identity);
                BGMusic.instance.PlaySFX(BGMusic.instance.pop);
                Destroy(col.gameObject);
                Destroy(gameObject);
        }
    }
}
