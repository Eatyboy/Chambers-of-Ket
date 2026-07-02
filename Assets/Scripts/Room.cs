using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class Room : Interactable
{
    [SerializeField] private Light[] ceilingLights;
    [SerializeField] private MeshRenderer[] ceilingLightsRenderers;

    [SerializeField] private Material ceilingLightOff;
    [SerializeField] private Material ceilingLightOn;

    public bool areCeilingLightsOn = true;
    public int openDoors = 0;
    [SerializeField] private float minDistanceToDisableShadows = 40f;
    [SerializeField] private float distanceCheckInterval = 0.1f;

    private void Awake()
    {
        ceilingLightsRenderers = new MeshRenderer[ceilingLights.Length];
        for (int i = 0; i < ceilingLights.Length; ++i)
        {
            Light light = ceilingLights[i];
            light.enabled = areCeilingLightsOn;
            ceilingLightsRenderers[i] = light.GetComponentInParent<MeshRenderer>();
            ceilingLightsRenderers[i].material = areCeilingLightsOn
                ? ceilingLightOn
                : ceilingLightOff;
        }
    }

    private void Start()
    {
        CheckLightDistance(this.GetCancellationTokenOnDestroy()).Forget();
    }

    public override void Interact(GameObject caller)
    {
        areCeilingLightsOn = !areCeilingLightsOn;
        for (int i = 0; i < ceilingLights.Length; ++i)
        {
            Light light = ceilingLights[i];
            light.enabled = areCeilingLightsOn;
            ceilingLightsRenderers[i].material = areCeilingLightsOn
                ? ceilingLightOn
                : ceilingLightOff;
        }
    }

    private async UniTask CheckLightDistance(CancellationToken ct = default)
    {
        while (true)
        {
            await UniTask.Delay(TimeSpan.FromSeconds(distanceCheckInterval), cancellationToken: ct);
            if (areCeilingLightsOn)
            {
                float distance = Vector3.Distance(transform.position, Player.Instance.transform.position);
                bool inRange = distance < minDistanceToDisableShadows;
                foreach (var light in ceilingLights)
                {
                    light.enabled = inRange;
                }
            }
        }
    }
}
