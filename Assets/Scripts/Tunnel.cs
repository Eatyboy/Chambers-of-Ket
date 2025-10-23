using System.Collections;
using UnityEngine;

public class Tunnel : MonoBehaviour
{
    [SerializeField] private Light[] ceilingLights;
    [SerializeField] private float minDistanceToDisableShadows = 40f;
    [SerializeField] private float distanceCheckInterval = 0.1f;

    private void Start()
    {
        StartCoroutine(CheckLightDistance());
    }

    // Update is called once per frame
    private IEnumerator CheckLightDistance()
    {
        while (true)
        {
            yield return new WaitForSeconds(distanceCheckInterval);

            float distance = Vector3.Distance(transform.position, Player.Instance.transform.position);
            bool inRange = distance < minDistanceToDisableShadows;
            foreach (var light in ceilingLights)
            {
                light.enabled = inRange;
            }
        }
    }
}
