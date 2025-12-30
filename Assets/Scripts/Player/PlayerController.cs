using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using UnityEngine;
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
    
    public GameObject muzzleFlash, impact; // placeholders for sprint 2 particles
    // Start is called before the first frame update
    void Start()
    {
        //interactCollider.size/2 is the same as interactCollider.bounds.extents, yet no 2 results in a larger overlapcollider???
        layerMask = LayerMask.GetMask("Interact");
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void OnUse()
    {
        Collider[] interactColliders = Physics.OverlapBox(interactCollider.bounds.center, interactCollider.bounds.extents, transform.rotation, layerMask);
        Vector3 pos = interactCollider.bounds.center + interactCollider.bounds.extents;
        Debug.DrawLine(pos, pos + transform.forward, Color.red, 1);
        print(interactCollider.size);
        if (interactColliders.Length > 0) // todo interact priority yes or no??
        {
            interactColliders[0].SendMessage("Interact", this, SendMessageOptions.DontRequireReceiver);
        }
    }

    public /*async*/ void PickUpItem(PickupItem pickup)
    {
        canMove = false;
        //Task<bool> addItemTask = inventory.AddItem(pickup);
        //bool itemAdded = await addItemTask;
        if (inventory.AddItem(pickup)) // if add is successful
        {
            canMove = true;
            RoomManager.Instance.MarkItemCollected(pickup.gameObject.scene.name, pickup.name);
        }
    }

    public void ShootGun()
    {
        RaycastHit hit;
        Debug.DrawRay(transform.position+transform.forward, transform.forward, Color.red, 1);
        Instantiate(muzzleFlash, transform.position+transform.forward, transform.rotation);
        if (Physics.Raycast(transform.position+transform.forward, transform.forward, out hit, 20))
        {
            print(hit.transform.name);
            Instantiate(impact, hit.point, Quaternion.LookRotation(hit.normal));
            if (hit.transform.GetComponent<Entity>() != null)
            {
                hit.transform.GetComponent<Entity>().Damage(10); // todo make damage be read from the equippedItem
            }
        }
    }
    void OnFire()
    {
        if (inventory.equippedItem != null)
        {
            ShootGun();
        }
    }

    void OnInventory()
    {
        if (!inventory.isOpen) inventory.ToggleInventory(); // player can open inventory, but is not in control of closing it
        // todo prevent all input depending on pause state - canMove or input.enabled?
        
        // close or open inventory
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
    
    public void Grab(EnemyController enemy)
    {
        print(enemy.name);
        canMove = false;
        transform.position = enemy.transform.position + enemy.transform.forward; // place in front
        transform.rotation = Quaternion.Euler(enemy.transform.eulerAngles + (Vector3.up * 180)); // flip to face enemy
        animator.SetTrigger("Grab");
    }
    public void SetPos(Vector3 pos)
    {
        controller.enabled = false;
        transform.position = pos;
        controller.enabled = true;
    }
    // Update is called once per frame
    void Update()
    {
        if (canMove)
        {
            // todo boost forward speed if sprinting
            controller.Move(moveInput.y * moveSpeed * Time.deltaTime * transform.forward);
            transform.Rotate(0, moveInput.x * Time.deltaTime * turnSpeed, 0);
        }

        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CameraTrigger"))
        {
            other.SendMessageUpwards("Activate", other.name, SendMessageOptions.DontRequireReceiver);
        }
    }
}
