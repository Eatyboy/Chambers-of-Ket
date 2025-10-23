using UnityEngine;

public class Button : Interactable
{
    public Interactable[] interactables;

    [SerializeField] private Transform button;
    [SerializeField] private Vector3 pushOffset;
    private Vector3 startPos;
    private Vector3 endPos;
    [SerializeField] private float timeToPress = 0.2f;

    private bool isMoving = false;
    private float move_t = 0.0f;

    private void Awake()
    {
        move_t = 0.0f;
        startPos = button.position;
        endPos = button.position + pushOffset;
    }

    private void Update()
    {
        if (isMoving)
        {
            float deltaT = Time.deltaTime / timeToPress;
            move_t = Mathf.Clamp01(move_t + deltaT);
            float actualMove_t = Mathf.Sin(Mathf.PI * move_t) * Mathf.Sin(Mathf.PI * move_t);
            button.position = Vector3.Lerp(startPos, endPos, actualMove_t);
            if (move_t >= 1.0f) isMoving = false;
        }
    }

    public override void Interact(GameObject caller)
    {
        if (isMoving) return;

        isMoving = true;
        move_t = 0.0f;

        AudioManager.Instance.PlayOneShot(AudioManager.Instance.buttonClickSound);
    }
}
