using UnityEngine;
using TMPro;

public class PopupManager : MonoBehaviour
{

    //[SerializeField] private GameObject popupPanel;
    [SerializeField] private TextMeshProUGUI popupText;
    private float popupTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (popupText.gameObject.activeInHierarchy)
        {
            popupTime -= Time.deltaTime;
            if (popupTime <= 0)
            {
                ClosePopup();
            }
        }
    }

    public void ShowPopup(string message, float time)
    {
        popupText.text = message;
        popupText.gameObject.SetActive(true);
        popupTime = time;
    }

    public void ClosePopup()
    {
        popupText.gameObject.SetActive(false);
    }

}
