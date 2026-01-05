using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    public Animator doorAnim;
    public bool isUnlocked;

    public Item key;
    public string scene; // scene to switch to

    public int doorIndex, nextDoorIndex; // index of this door, and index of the door it leads to
    // Start is called before the first frame update
    void Start()
    {
        doorAnim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenDoor()
    {
        if (isUnlocked)
        {
            GameManager.instance.EnterDoor(this);
        }
        else if (key!=null)
        {
            if(GameManager.player.inventory.hasItem(key))
            {
                Unlock();
            }
        }
        else
        {
            // key is null and door is locked, must be opened some other way
            print(gameObject.name + " locked");// todo display locked message
        }
    }

    public bool TryUnlock()
    {
        return GameManager.player.inventory.hasItem(key);
    }

    public void Unlock()
    {
        print(gameObject.name + " unlocked");
        if (isUnlocked) return; // prevent unnecessary saving
        RoomManager.Instance.MarkDoorUnlocked(gameObject.scene.name, name);
        isUnlocked = true;
        // todo display unlocked message
    }
    public void DoorAnimation()
    {
        if(doorAnim!=null)doorAnim.Play("open");
    }

    public void MoveToTransition()
    {
        transform.SetPositionAndRotation(CameraManager.instance.doorAnchor.transform.position, CameraManager.instance.doorAnchor.transform.rotation);
    }
}
