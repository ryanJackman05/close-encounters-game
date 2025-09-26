using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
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
    public float moveSpeed, turnSpeed;
    public bool canMove;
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
        if (interactColliders.Length > 0) // interact priority??
        {
            Debug.DrawLine(interactCollider.bounds.center, interactColliders[0].transform.position, Color.red, 1);
            interactColliders[0].SendMessage("Interact", this, SendMessageOptions.DontRequireReceiver);
        }
    }
    void OnFire()
    {
        animator.SetTrigger("Fire");
    }

    public void Climb(Transform climbableSurface)
    {
        Debug.Log(climbableSurface.position);
        
        controller.enabled = false; // must be disabled to override the root motion being applied by animator (i think)
        float y = transform.position.y;
        Vector3 climbPos = climbableSurface.position-climbableSurface.forward;
        transform.SetPositionAndRotation(climbPos, climbableSurface.rotation);
        controller.enabled = true;
        
        // determine if drop or ascent (height difference)
        
        
        animator.SetTrigger("Climb");
        //transform.position = new Vector3(climbPos.x, 10, climbPos.z);
    }
    // Update is called once per frame
    void Update()
    {
        if (canMove)
        {
            // boost forward speed if sprinting
            controller.Move(moveInput.y * moveSpeed * Time.deltaTime * transform.forward);
            transform.Rotate(0, moveInput.x * Time.deltaTime * turnSpeed, 0);
        }
    }
}
