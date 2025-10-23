using System.Collections;
using TMPro;
using UnityEngine;

public class TextPopupTrigger : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private string message = "message";
    [SerializeField] private float duration = 5.0f;
    private bool wasTriggered = false;

    private void Awake()
    {
        wasTriggered = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!wasTriggered) StartCoroutine(ShowText());
    }

    private IEnumerator ShowText()
    {
        wasTriggered = true;
        text.gameObject.SetActive(true);
        text.text = message;

        yield return new WaitForSeconds(duration);

        text.gameObject.SetActive(false);
    }
}
