using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class Tunnel : MonoBehaviour
{
    [SerializeField] private Light[] ceilingLights;
    [SerializeField] private float minDistanceToDisableShadows = 40f;
    [SerializeField] private float distanceCheckInterval = 0.1f;

    private void Start()
    {
        CheckLightDistance(this.GetCancellationTokenOnDestroy()).Forget();
    }

    // Update is called once per frame
    private async UniTask CheckLightDistance(CancellationToken ct = default)
    {
        while (true)
        {
            await UniTask.WaitForSeconds(distanceCheckInterval, cancellationToken: ct);

            float distance = Vector3.Distance(transform.position, Player.Instance.transform.position);
            bool inRange = distance < minDistanceToDisableShadows;
            foreach (var light in ceilingLights)
            {
                light.enabled = inRange;
            }
        }
    }
}
