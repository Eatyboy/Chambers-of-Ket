using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MultiSwitchDoor : Interactable
{
    [SerializeField] private Door door;
    [SerializeField] private GameObject[] switches;
    private HashSet<GameObject> onSwitches = new();

    public override void Interact(GameObject caller)
    {
        if (switches.Contains(caller))
        {
            if (onSwitches.Contains(caller)) onSwitches.Remove(caller);
            else onSwitches.Add(caller);
        }

        if (onSwitches.Count == switches.Length && !door.isOpen) door.Interact(gameObject);
        else if (door.isOpen) door.Interact(gameObject);
    }
}
