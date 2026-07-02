using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using FMOD.Studio;
using FMODUnity;
using Cysharp.Threading.Tasks;

public class Player : MonoBehaviour
{
    public static Player Instance;

    private InputSystem_Actions ctrl;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Light flashlight;
    [SerializeField] private CinemachinePanTilt panTilt;
    [SerializeField] private Vector3 startPosition;

    public LayerMask playerLayerMask;

    [SerializeField] private Color flashlightOnAmbientLight;
    [SerializeField] private Color flashlightOffAmbientLight;

    [SerializeField] private float movementSpeed = 10f;
    public float lookSensitivity = 1.0f;

    private Switch currentSwitch = null;
    private Button currentButton = null;
    public QuantumObject currentEntangleable = null;

    public bool flashlightOn = true;

    private EventInstance footsteps;
    private bool isWalking = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;

        ctrl = new();
    }

    private void Start()
    {
        flashlight.enabled = flashlightOn;
        RenderSettings.ambientLight = flashlightOn 
            ? flashlightOnAmbientLight
            : flashlightOffAmbientLight;

        transform.position = startPosition;

        footsteps = AudioManager.Instance.CreateEventInstance(AudioManager.Instance.walkSound);
    }

    private void OnEnable()
    {
        ctrl.Enable();
        ctrl.Player.Interact.performed += OnInteract;
        ctrl.Player.Flashlight.performed += OnToggleFlashlight;
        ctrl.Player.Pause.performed += TogglePause;
    }

    private void OnDisable()
    {
        ctrl.Player.Interact.performed -= OnInteract;
        ctrl.Player.Flashlight.performed -= OnToggleFlashlight;
        ctrl.Player.Pause.performed -= TogglePause;
        ctrl.Disable();
    }

    private void UpdateFootstepSound()
    {
        if (isWalking)
        {
            footsteps.getPlaybackState(out PLAYBACK_STATE playbackState);
            if (playbackState.Equals(PLAYBACK_STATE.STOPPED))
            {
                footsteps.start();
            }
        }
        else
        {
            footsteps.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        }
    }

    private void FixedUpdate()
    {
        float fdt = Time.fixedDeltaTime;
        Vector2 moveDir = ctrl.Player.Move.ReadValue<Vector2>();
        Vector2 movement = moveDir * movementSpeed;
        Quaternion rot = Quaternion.AngleAxis(panTilt.PanAxis.Value, Vector3.up);
        rb.linearVelocity = rot * new Vector3(movement.x, rb.linearVelocity.y, movement.y);

        flashlight.transform.rotation = Quaternion.Euler(panTilt.TiltAxis.Value, panTilt.PanAxis.Value, 0);

        isWalking = !Mathf.Approximately(moveDir.magnitude, 0);

        UpdateFootstepSound();
    }

    private void OnInteract(InputAction.CallbackContext ctx)
    {
        footsteps.start();
        if (currentSwitch != null)
        {
            foreach (Interactable interactable in currentSwitch.interactables)
            {
                if (interactable != null) interactable.Interact(currentSwitch.gameObject);
            }
        }
        if (currentButton != null)
        {
            foreach (Interactable interactable in currentButton.interactables)
            {
                if (interactable != null) interactable.Interact(currentButton.gameObject);
            }
        }
    }

    private void OnToggleFlashlight(InputAction.CallbackContext ctx)
    {
        flashlightOn = !flashlightOn;
        flashlight.enabled = flashlightOn;
        RenderSettings.ambientLight = flashlightOn
            ? flashlightOnAmbientLight
            : flashlightOffAmbientLight;
        AudioManager.Instance.PlayOneShot(AudioManager.Instance.buttonClickSound);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Switch"))
        {
            currentSwitch = other.GetComponent<Switch>();
            InteractPopup.Instance.OpenPopup();
        }
        else if (other.CompareTag("Button"))
        {
            currentButton = other.GetComponent<Button>();
            InteractPopup.Instance.OpenPopup();
        }
        else if (other.CompareTag("Entangleable"))
        {
            currentEntangleable = other.GetComponentInParent<QuantumObject>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Switch") && other.GetComponent<Switch>() == currentSwitch)
        {
            currentSwitch = null;
            InteractPopup.Instance.ClosePopup();
        } else if (other.CompareTag("Button") && other.GetComponent<Button>() == currentButton)
        {
            currentButton = null;
            InteractPopup.Instance.ClosePopup();
        } else if (other.CompareTag("Entangleable") && other.GetComponentInParent<QuantumObject>() == currentEntangleable)
        {
            Disentangle().Forget();
        }
    }

    private async UniTask Disentangle()
    {
        await UniTask.WaitForEndOfFrame();
        currentEntangleable = null;
    }

    private void TogglePause(InputAction.CallbackContext ctx)
    {
        if (PauseMenu.Instance.paused) PauseMenu.Instance.UnpauseGame();
        else PauseMenu.Instance.PauseGame();
    }
}
