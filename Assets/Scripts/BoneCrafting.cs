using UnityEngine;

public class BoneCrafting : MonoBehaviour
{
    [SerializeField] private GameObject sharpenedBonePrefab;
    private CraftableItem thisItem;
    private bool crafting = false; //prevents the same craft code from running multiple times on multicollisions
    void Awake()
    {
        thisItem = GetComponent<CraftableItem>();
    }

    void OnCollisionEnter(Collision col)
    {
        if (crafting) return;

        CraftableItem otherItem = col.gameObject.GetComponent<CraftableItem>();

        if (otherItem == null) return;

        if (otherItem.itemId == "stone")
        { 
            crafting = true;
            //Destroy(col.gameObject);
            BGMusic.instance.PlaySFX(BGMusic.instance.pop);
            Instantiate(sharpenedBonePrefab, transform.position, Quaternion.identity);
            Vector3 secondBonePos = new Vector3(transform.position.x, transform.position.y, transform.position.z - 0.2f);
            Instantiate(sharpenedBonePrefab, secondBonePos, Quaternion.Euler(0,180f,0)); //other bone mirrored
            Destroy(gameObject);
        }
    }
}
