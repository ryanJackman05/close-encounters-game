using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public enum Type
    {
        Interact,
        Item,
        Climbable
    }
    public Type type;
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
                break;
            case Type.Climbable:
                Debug.Log("climb");
                Climb(player);
                break;
        }
    }

    void Climb(PlayerController player)
    {
        player.Climb(transform);
    }
}
