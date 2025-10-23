using UnityEngine;

public class QuantumRoom : MonoBehaviour
{
    [SerializeField] private Room[] rooms;
    [SerializeField] private QuantumObject quantumObject;

    public void ChangeRooms()
    {
        //quantumObject.room = rooms[quantumObject.currentState];
    }

    private void FixedUpdate()
    {
        foreach (Room room in rooms)
        {
            if (Vector3.Distance(Player.Instance.transform.position, room.transform.position) <= 20f)
            {
                quantumObject.room = room;
            }
        }
    }
}
