using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
 * this class sits next to a door component, and will unlock the door after a certain number of "Activations"
 */
public class DoorUnlocker : MonoBehaviour
{
    public int activationsTillUnlock; // How many times this object must receive Activate before unlocking the door

    private int activationsLeft;
    // Start is called before the first frame update
    void Start()
    {
        activationsLeft = activationsTillUnlock;
    }

    // Update is called once per frame
    void Activate()
    {
        activationsLeft--;
        if (activationsLeft == 0)
        {
            GetComponent<Door>().Unlock();
        }
    }
}
