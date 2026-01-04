using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public enum Type
    {
        Interact,
        Item,
        Climbable,
        Door
    }
    public Type type;

    public Item keyItem; // for triggering an event/cutscene
    public GameObject activateTarget; // Object that will receive "Activate" message
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact(PlayerController player) // does this need to be passed in? could use gamemanager.player
    {
        switch (type)
        {
            case Type.Interact:
                Debug.Log(gameObject.name);
                break;
            case Type.Item:
                Debug.Log(gameObject.name+" pickup");
                PickupItem i = GetComponent<PickupItem>();
                if (i != null) player.PickUpItem(i);
                break;
            case Type.Climbable:
                Debug.Log("climb");
                Climb(player); // probably should call climb directly
                break;
            case Type.Door:
                Door d = GetComponent<Door>();
                if (d != null) d.OpenDoor();
                break;
        }
    }

    void Climb(PlayerController player)
    {
        player.Climb(transform);
    }

    void Interact()
    {
        
    }

    public bool Interact(Item key) // for use from Inventory
    {
        if (key == keyItem || keyItem == null)
        {
            if(activateTarget!=null) activateTarget.SendMessage("Activate");
            SendMessage("Activate", SendMessageOptions.DontRequireReceiver);
            return true;
        }
        else return false;
    }
}
