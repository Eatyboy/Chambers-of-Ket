using UnityEngine;

public class Door : Interactable
{
    [SerializeField] private Vector3 openOffset; 
    [SerializeField] private float timeToOpen = 0.5f;
    private Vector3 closedPosition;
    private Vector3 openPosition;
    private float closedY;

    [SerializeField] private Room room;

    private bool isMoving = false;
    private float move_t = 0.0f;
    public bool isOpen = false;

    private void Awake()
    {
        isMoving = false;
        closedY = isOpen
            ? transform.position.y - openOffset.y
            : transform.position.y;
        SetPositions();
        if (isOpen && room != null) room.openDoors++;
    }

    public void SetPositions()
    {
        if (isOpen)
        {
            openPosition = new(transform.position.x, closedY + openOffset.y, transform.position.z);
            closedPosition = openPosition - openOffset;
            if (!isMoving) move_t = 1.0f;
        }
        else
        {
            closedPosition = new(transform.position.x, closedY, transform.position.z);
            openPosition = closedPosition + openOffset;
            if (!isMoving) move_t = 0.0f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isMoving)
        {
            float deltaT = isOpen
                ? Time.deltaTime / timeToOpen
                : -Time.deltaTime / timeToOpen;
            move_t = Mathf.Clamp01(move_t + deltaT);
            transform.position = Vector3.Lerp(closedPosition, openPosition, move_t);
            if (isOpen && move_t >= 1.0f) isMoving = false;
            if (!isOpen && move_t <= 0.0f) isMoving = false;
        }
    }

    public override void Interact(GameObject caller)
    {
        isOpen = !isOpen;
        isMoving = true;

        if (room != null) room.openDoors += isOpen ? 1 : -1;

        AudioManager.Instance.PlayOneShot(AudioManager.Instance.doorSound);
    }

    [ContextMenu("SetOpenPosition")]
    public void SetOpenPosition()
    {
        openPosition = transform.position;
    }

    [ContextMenu("SetClosePosition")]
    public void SetClosedPosition()
    {
        closedPosition = transform.position;
    }
}
