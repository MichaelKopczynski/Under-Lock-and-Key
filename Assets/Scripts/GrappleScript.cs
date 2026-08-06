using UnityEngine;

public class GrappleScript : MonoBehaviour
{
    [SerializeField] private Transform grappleRope;
    [SerializeField] private Transform ceilingGrate;
    [SerializeField] private Transform escapeBox;

    private bool grapplePlaced = false;

    void Awake()
    {
        grappleRope.gameObject.SetActive(false);
        escapeBox.gameObject.SetActive(false);
    }

    public bool getGrapplePlaced()
    {
        return grapplePlaced;
    }
    void OnCollisionEnter(Collision col)
    {

        CraftableItem otherItem = col.gameObject.GetComponent<CraftableItem>();

        if (otherItem == null) return;

        if (otherItem.itemId == "grapple")
        {
            Destroy(col.gameObject);
            Destroy(ceilingGrate.gameObject);
            BGMusic.instance.PlaySFX(BGMusic.instance.grate);
            grappleRope.gameObject.SetActive(true);
            escapeBox.gameObject.SetActive(true);
        }
    }

}
