using UnityEngine;

public class Switch : Interactable
{
    public Interactable[] interactables;

    [SerializeField] private Transform lever;
    [SerializeField] private Vector3 offRotation;
    [SerializeField] private Vector3 onRotation;
    [SerializeField] private float timeToOn = 0.2f;

    private bool isMoving = false;
    private float move_t = 0.0f;
    public bool isOn = false;

    private void Awake()
    {
        lever.localRotation = Quaternion.Euler(isOn ? onRotation : offRotation);
        move_t = isOn ? 1.0f : 0.0f;
    }

    private float ExpEaseIn(float x) => x == 0 ? 0 : Mathf.Pow(2, 10 * x - 10);

    private void Update()
    {
        if (isMoving)
        {
            float deltaT = isOn
                ? Time.deltaTime / timeToOn
                : -Time.deltaTime / timeToOn;
            move_t = Mathf.Clamp01(move_t + deltaT);
            lever.localRotation = Quaternion.Euler(Vector3.Lerp(offRotation, onRotation, Mathf.SmoothStep(0, 1, move_t)));
            if (isOn && move_t >= 1.0f) isMoving = false;
            if (!isOn && move_t <= 0.0f) isMoving = false;
        }
    }

    public override void Interact(GameObject caller)
    {
        isOn = !isOn;
        isMoving = true;
        AudioManager.Instance.PlayOneShot(AudioManager.Instance.leverSound);
    }
}
