using System.Collections.Generic;
using System.Net.NetworkInformation;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class QuantumState
{
    public Transform state;
    public string stateName;
    public bool isVisible;
    public Collider visibilityCollider;

    public QuantumState(Transform state, float colRadius, string stateName="state")
    {
        this.state = state;
        this.stateName = stateName;
        isVisible = false;

        var newVisCol = state.gameObject.AddComponent<SphereCollider>();
        newVisCol.isTrigger = true;
        newVisCol.radius = colRadius;
        newVisCol.center = Vector3.zero;
        visibilityCollider = newVisCol;
    }

    public QuantumState(Transform state, Vector3 colSize, string stateName="state")
    {
        this.state = state;
        this.stateName = stateName;
        isVisible = false;

        var newVisCol = state.gameObject.AddComponent<BoxCollider>();
        newVisCol.isTrigger = true;
        newVisCol.size = colSize;
        newVisCol.center = Vector3.zero;
        visibilityCollider = newVisCol;
    }
}

public class QuantumObject : MonoBehaviour
{
    [SerializeField] private Transform stateContainer;
    [SerializeField] private Transform actualObject;
    [SerializeField] private Collider objVisCol;
    private BoxCollider objEntangleCol;
    private ParticleSystem particles;
    private bool wasRoomDark = false;
    
    [SerializeField] private LayerMask occlusionMask;

    public Room room;

    public UnityEvent stateChangeEvent;

    public QuantumState[] possibleStates;
    public int stateCount;
    public int currentState = 0;
    public bool isObserved = false;

    [SerializeField] private int initialState = 0;
    [SerializeField] private bool randomizeInitialState = false;
    [SerializeField] private bool entangleable = false;

    [SerializeField] private float autoChangeCooldown = 6f;
    private float timeSinceLastAutoChange = 0.0f;
    private bool hasBeenUnobserved = false;

    [SerializeField] private bool debugMode = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeSinceLastAutoChange = 0.0f;
        hasBeenUnobserved = false;
        isObserved = false;

        if (actualObject.TryGetComponent<ParticleSystem>(out ParticleSystem particleSystem))
        {
            particles = particleSystem;
        }
        else
        {
            particles = null;
        }

        stateCount = stateContainer.childCount;
        possibleStates = new QuantumState[stateCount];
        objVisCol = actualObject.GetComponent<Collider>(); 
        if (objVisCol is BoxCollider objBoxCol)
        {
            for (int i = 0; i < stateCount; ++i)
            {
                possibleStates[i] = new(stateContainer.GetChild(i), objBoxCol.size, $"State {i}");
            }
        }
        else if (objVisCol is SphereCollider objSphereCol)
        {
            for (int i = 0; i < stateCount; ++i)
            {
                possibleStates[i] = new(stateContainer.GetChild(i), objSphereCol.radius, $"State {i}");
            }
        }
        else
        {
            Debug.LogError("objVisCols must be either a box or sphere collider");
        }

        if (entangleable)
        {
            objEntangleCol = actualObject.GetComponentInChildren<BoxCollider>();
        }

        if (randomizeInitialState) initialState = Random.Range(0, stateCount);
        SetState(initialState);
    }

    // Update is called once per frame
    void Update()
    {
        bool isRoomNowDark = IsRoomDark();
        if (isRoomNowDark && !wasRoomDark) particles.Stop();
        else if (!isRoomNowDark && wasRoomDark) particles.Play();
        wasRoomDark = isRoomNowDark;

        bool isNowVisible = IsVisible(objVisCol);
        for (int i = 0; i < possibleStates.Length; ++i)
        {
            QuantumState state = possibleStates[i];
            state.isVisible = (currentState == i)
                ? isObserved
                : IsVisible(state.visibilityCollider);
        }

        if (isNowVisible && !isObserved) OnObserved();
        else if (!isNowVisible && isObserved) OnUnobserved();

        isObserved = isNowVisible;

        if (hasBeenUnobserved)
        {
            timeSinceLastAutoChange += Time.deltaTime;
            if (timeSinceLastAutoChange > autoChangeCooldown && !isObserved)
            {
                ChangeToRandomState();
                timeSinceLastAutoChange = 0.0f;
            }
        }
    }

    public void OnObserved()
    {
        if (debugMode) Debug.Log($"{gameObject.name} is now observed");
        possibleStates[currentState].isVisible = true;
    }

    public void OnUnobserved()
    {
        ChangeToRandomState();
        hasBeenUnobserved = true;
        if (debugMode) Debug.Log($"{gameObject.name} is no longer observed");
    }

    private void ChangeToRandomState()
    {
        bool allStatesObserved = true;
        List<int> unobservedStateIndices = new();
        for (int i = 0; i < stateCount; ++i)
        {
            QuantumState state = possibleStates[i];
            if (!state.isVisible)
            {
                allStatesObserved = false;
                unobservedStateIndices.Add(i);
            }
        }

        if (allStatesObserved) return;

        int newStateIdx = unobservedStateIndices[Random.Range(0, unobservedStateIndices.Count)];
        Vector3 initialPosition = actualObject.transform.position;
        SetState(newStateIdx);
        Vector3 finalPosition = actualObject.transform.position;
        Vector3 positionDelta = finalPosition - initialPosition;
        if (entangleable)
        {
            Collider[] playerCols = Physics.OverlapBox(objEntangleCol.bounds.center, objEntangleCol.size, Quaternion.identity, Player.Instance.playerLayerMask);
            if (playerCols.Length > 0 
                && Player.Instance.currentEntangleable == null)
            {
                Player.Instance.currentEntangleable = this;
            }
            else if (playerCols.Length == 0 
                && Player.Instance.currentEntangleable != null 
                && Player.Instance.currentEntangleable == this)
            {
                Player.Instance.currentEntangleable = null;
            }
            if (Player.Instance.currentEntangleable != null
                && Player.Instance.currentEntangleable == this
                && IsRoomDark()
                && room.openDoors == 0)
            {
                Player.Instance.transform.position += positionDelta;
            }
        }
        if (debugMode) Debug.Log($"{gameObject.name} changed to {possibleStates[newStateIdx].stateName}");
    }

    public void SetState(int stateIdx)
    {
        if (stateIdx < 0 || stateIdx >= stateCount)
        {
            Debug.LogError($"{stateIdx} is not a valid state index");
            return;
        }

        currentState = stateIdx;
        Transform newState = possibleStates[currentState].state;
        actualObject.transform.SetPositionAndRotation(newState.position, newState.rotation);
        actualObject.transform.localScale = newState.localScale;

        stateChangeEvent.Invoke();
    }

    private bool IsRoomDark()
    {
        return (room != null
            && !room.areCeilingLightsOn
            /* && room.openDoors == 0 */
            && !Player.Instance.flashlightOn);
    }

    private Vector3[] checkPoints = new Vector3[5];
    private bool IsVisible(Collider visCol)
    {
        // Light check
        if (IsRoomDark()) return false;

        // Frustum check
        Plane[] frustumPlanes = GeometryUtility.CalculateFrustumPlanes(Camera.main);
        if (visCol is BoxCollider boxCol)
        {
            if (!GeometryUtility.TestPlanesAABB(frustumPlanes, boxCol.bounds)) return false;
        }
        else if (visCol is SphereCollider sphereCol)
        {
            foreach (Plane plane in frustumPlanes)
            {
                float dist = plane.GetDistanceToPoint(sphereCol.bounds.center);
                if (dist < -sphereCol.radius) return false;
            }
        }

            // Raycast check
        GetCheckPoints(visCol, checkPoints);

        foreach (Vector3 point in checkPoints)
        {
            if (IsPointVisible(point, Camera.main, occlusionMask))
            {
                if (debugMode) Debug.DrawLine(Camera.main.transform.position, point, Color.green);
                return true;
            }
                if (debugMode) Debug.DrawLine(Camera.main.transform.position, point, Color.red);
        }

        return false;
    }

    public static bool IsPointVisible(Vector3 point, Camera cam, LayerMask obstructionMask)
    {
        Vector3 origin = cam.transform.position;
        Vector3 dir = point - origin;
        float dist = dir.magnitude - 0.01f;
        bool isBlocked = Physics.Raycast(origin, dir, dist, obstructionMask, QueryTriggerInteraction.Ignore);
        return !isBlocked;
    }

    public static void GetCheckPoints(Collider col, Vector3[] visibilityCheckPoints)
    {
        if (visibilityCheckPoints.Length != 5)
        {
            Debug.LogError("visibilityCheckPoints must have a length of 5");
            return;
        }

        Bounds bounds = col.bounds;
        visibilityCheckPoints[0] = bounds.center;
        visibilityCheckPoints[1] = bounds.center + new Vector3(bounds.extents.x, 0, 0);
        visibilityCheckPoints[2] = bounds.center - new Vector3(bounds.extents.x, 0, 0);
        visibilityCheckPoints[3] = bounds.center + new Vector3(0, 0, bounds.extents.y);
        visibilityCheckPoints[4] = bounds.center - new Vector3(0, 0, bounds.extents.y);
    }

    private void OnDrawGizmos()
    {
        if (!debugMode) return;
        if (!Application.isPlaying) return;

        foreach (QuantumState state in possibleStates)
        {
            if (state == null || state.state == null) continue;

            Gizmos.color = state.isVisible ? Color.green : Color.red;
            if (state.visibilityCollider is BoxCollider boxCol)
                Gizmos.DrawWireCube(state.state.position, boxCol.size);
            else if (state.visibilityCollider is SphereCollider sphereCol)
                Gizmos.DrawWireSphere(state.state.position, sphereCol.radius);

        }
    }
}
