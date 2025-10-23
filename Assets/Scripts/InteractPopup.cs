using TMPro;
using UnityEngine;

public class InteractPopup : MonoBehaviour
{
    public static InteractPopup Instance;
    
    private GameObject text;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;
        
        text = gameObject;
        ClosePopup();
    }

    public void OpenPopup()
    {
        text.SetActive(true);
    }

    public void ClosePopup()
    {
        text.SetActive(false);
    }
}
