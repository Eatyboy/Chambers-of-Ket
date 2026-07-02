using Cysharp.Threading.Tasks;
using System;
using System.Threading;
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
        if (!wasTriggered) ShowText(this.GetCancellationTokenOnDestroy()).Forget();
    }

    private async UniTask ShowText(CancellationToken ct = default)
    {
        wasTriggered = true;
        text.gameObject.SetActive(true);
        text.text = message;

        await UniTask.Delay(TimeSpan.FromSeconds(duration), cancellationToken: ct);

        text.gameObject.SetActive(false);
    }
}
