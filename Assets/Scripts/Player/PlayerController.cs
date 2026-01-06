using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Debug = UnityEngine.Debug;

public class PlayerController : MonoBehaviour
{
    private Vector2 moveInput;
    private CharacterController controller;
    private Animator animator;
    int layerMask;
    public BoxCollider interactCollider;
    public Inventory inventory;
    public float moveSpeed, turnSpeed;
    public bool canMove, grabbed;
    private float currentGrabStamina; // the current remaining strength in the enemies grabbed, reduced by mashing E or MouseL
    
    public GameObject muzzleFlash, impact; // placeholders for sprint 2 particles

    private EnemyController grabbingEnemy; // the controller of the enemy currently holding the player
    // Start is called before the first frame update
    void Start()
    {
        layerMask = LayerMask.GetMask("Interact");
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    } 
    // Update is called once per frame
    void Update()
    {
        if (currentGrabStamina > 0)
        {
            currentGrabStamina -= Time.deltaTime;
        }
        else if (grabbingEnemy != null)
        {
            EscapeGrab();
        }
        if (canMove)
        {
            // todo boost forward speed if sprinting
            controller.Move(moveInput.y * moveSpeed * Time.deltaTime * transform.forward);
            transform.Rotate(0, moveInput.x * Time.deltaTime * turnSpeed, 0);
        }
    }
    
    // ###############################
    // INPUT HANDLERS
    // ###############################
    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
    void OnUse()
    {
        // todo interactCollider.size/2 is the same as interactCollider.bounds.extents, yet no 2 results in a larger overlapcollider???
        Collider[] interactColliders = Physics.OverlapBox(interactCollider.bounds.center, interactCollider.bounds.extents, transform.rotation, layerMask);
        Vector3 pos = interactCollider.bounds.center + interactCollider.bounds.extents;
        Debug.DrawLine(pos, pos + transform.forward, Color.red, 1);
        //print(interactCollider.size);
        if (interactColliders.Length > 0) // todo decide interact priority yes or no??
        {
            interactColliders[0].SendMessage("Interact", this, SendMessageOptions.DontRequireReceiver);
        }
    }
    void OnFire()
    {
        if (grabbingEnemy != null && grabbed)
        {
            currentGrabStamina -= 0.4f;
        }
        if (inventory.equippedItem != null)
        {
            ShootGun();
        }
    }
    void OnReload()
    {
        if (inventory.equippedItem != null && !grabbed && canMove)
        {
            ReloadGun();
        }
    }
    void OnInventory()
    {
        if (!inventory.isOpen) inventory.ToggleInventory(); // player can open inventory, but is not in control of closing it
        // todo prevent all input depending on pause state - canMove or input.enabled?
        
        // close or open inventory
    }
    
    // ###############################
    // ACTION METHODS
    // ###############################
    public /*async*/ void PickUpItem(PickupItem pickup)
    {
        canMove = false;
        //Task<bool> addItemTask = inventory.AddItem(pickup);
        //bool itemAdded = await addItemTask;
        if (inventory.AddItem(pickup)) // if add is successful
        {
            canMove = true;
            RoomManager.Instance.MarkItemCollected(pickup.gameObject.scene.name, pickup.name);
            GameManager.instance.SetEventText("Got "+pickup.item.name+'.');
        }
    }
    public void ShootGun()
    {
        if(inventory.equippedItem == null) return; // check if gun is equipped
        
        Weapon gun = inventory.TryShoot(); // check if gun is loaded
        if (gun == null)
        {
            //play gun click sound effect
            return;
        }
        SoundManager.Instance.PlaySound("pistol_shot");
        
        RaycastHit hit;
        Debug.DrawRay(transform.position+transform.forward, transform.forward, Color.red, 1);
        Instantiate(muzzleFlash, transform.position+transform.forward, transform.rotation);
        if (Physics.Raycast(transform.position+transform.forward, transform.forward, out hit, 40))
        {
            Instantiate(impact, hit.point, Quaternion.LookRotation(hit.normal));
            if (hit.transform.GetComponent<Entity>() != null)
            {
                print("Hit "+ hit.transform.name);
                hit.transform.GetComponent<Entity>().Damage(gun.damage);
            }
            if (hit.transform.GetComponent<EnemyController>() != null)
            {
                hit.transform.GetComponent<EnemyController>().Hit(0.1f); // todo add stun value to Weapon class
            }
            
        }
    }

    public void ReloadGun()
    {
        if (inventory.TryReload())
        {
            GameManager.instance.SetEventText("Reloaded");
        }
        else
        {
            GameManager.instance.SetEventText("No ammo to reload!");
        }
    }
    public void Climb(Transform climbableSurface)
    {
        Quaternion rotation = climbableSurface.rotation;
        Vector3 climbPos = climbableSurface.position-climbableSurface.forward;
        string triggerName = "Climb";
        
        // determine if drop or ascent (height difference)
        if (climbableSurface.transform.position.y < transform.position.y)
        {
            rotation = Quaternion.LookRotation(-climbableSurface.forward, transform.up);
            climbPos = climbableSurface.position+climbableSurface.forward;
            triggerName = "Drop";
        }
        
        controller.enabled = false; // must be disabled to override the root motion being applied by animator (i think)
        climbPos.y = transform.position.y;
        transform.SetPositionAndRotation(climbPos, rotation);
        controller.enabled = true;
        
        animator.SetTrigger(triggerName);
        //transform.position = new Vector3(climbPos.x, 10, climbPos.z);
    }
    
    public bool Grab(EnemyController enemy) // called by enemy when grabbing player
    {
        if (grabbed) return false;
        grabbingEnemy = enemy;
        canMove = false;
        grabbed = true;
        transform.position = enemy.transform.position + enemy.transform.forward; // place in front
        transform.rotation = Quaternion.Euler(enemy.transform.eulerAngles + (Vector3.up * 180)); // flip to face enemy
        animator.SetTrigger("Grab");
        currentGrabStamina = enemy.grabStamina; // set stamina
        return true;
    }
    public void EscapeGrab() // called to release the player from the grab
    {
        canMove = true;
        grabbed = false;
        animator.SetTrigger("EscapeGrab");
        grabbingEnemy.Stun();
        grabbingEnemy = null;
    }
    public void SetPos(Vector3 pos)
    {
        controller.enabled = false;
        transform.position = pos;
        controller.enabled = true;
    }
    public void SetRot(float rotationY)
    {
        print("rot"+rotationY);
        controller.enabled = false;
        transform.rotation = Quaternion.Euler(Vector3.up * rotationY);
        controller.enabled = true;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CameraTrigger"))
        {
            other.SendMessageUpwards("Activate", other.name, SendMessageOptions.DontRequireReceiver);
        }
    }
    public void Die()
    {
        print("Player death");
        //animator.SetTrigger("Die");
        //CameraManager.instance.DeathScene();
        //GameManager.instance.GameOver()
    }
}
