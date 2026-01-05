using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
 * this class sits next to a door component, and will unlock the door after a certain number of "Activations"
 */
public class DoorUnlocker : MonoBehaviour
{
    public int activationsTillUnlock; // How many times this object must receive Activate before unlocking the door

    private int activationsLeft = -1;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Activate()
    {
        if(activationsLeft == -1) // if the activationsLeft field has not been updated, assume Unlocker is untouched
            activationsLeft = activationsTillUnlock;
        
        activationsLeft--;
        if (activationsLeft == 0)
        {
            GetComponent<Door>().Unlock();
        }
        RoomManager.Instance.UpdateDoorUnlocker(gameObject.scene.name, name, activationsTillUnlock - activationsLeft);
    }

    public void QuietActivate() // unlock without replaying cutscene
    {
        if(activationsLeft == -1) // if the activationsLeft field has not been updated, assume Unlocker is untouched
            activationsLeft = activationsTillUnlock;
        print("Acc");
        activationsLeft--;
        if (activationsLeft == 0)
        {
            GetComponent<Door>().Unlock();
        }
    }

    public void QuietUnlock()
    {
        GetComponent<Door>().Unlock();
    }
}
