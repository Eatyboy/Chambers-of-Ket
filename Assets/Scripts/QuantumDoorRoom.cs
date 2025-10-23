using UnityEngine;

public class QuantumDoorRoom : MonoBehaviour
{
    [SerializeField] private QuantumObject quantumObject;
    [SerializeField] private GameObject[] walls;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        quantumObject.stateChangeEvent.AddListener(OnQuantumStateChange);
        if (walls.Length != quantumObject.stateCount) Debug.LogError("must have the same number of walls as quantum states");
        OnQuantumStateChange();
    }

    void OnQuantumStateChange()
    {
        for (int i = 0; i < walls.Length; ++i)
        {
            if (i == quantumObject.currentState) walls[i].SetActive(false);
            else walls[i].SetActive(true);
        }
    }
}
