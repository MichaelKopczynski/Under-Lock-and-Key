using UnityEngine;

public class CraftableItem : MonoBehaviour
{
    [SerializeField] private string itemName;
    public string itemId => itemName;
}
