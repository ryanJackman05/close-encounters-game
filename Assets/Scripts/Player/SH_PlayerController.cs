using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.InputSystem;
using Debug = UnityEngine.Debug;

public class SH_PlayerController : MonoBehaviour
{
    private Vector2 moveInput;
    private CharacterController controller;
    int layerMask;
    public BoxCollider interactCollider;
    public float moveSpeed, turnSpeed;
    // Start is called before the first frame update
    void Start()
    {
        //interactCollider.size/2 is the same as interactCollider.bounds.extents, yet no 2 results in a larger overlapcollider???
        layerMask = LayerMask.GetMask("Interact");
        controller = GetComponent<CharacterController>();
    }

    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void OnUse()
    {
        Collider[] interactColliders = Physics.OverlapBox(interactCollider.bounds.center, interactCollider.bounds.extents, transform.rotation, layerMask);
        if (interactColliders.Length > 0)
        {
            Debug.DrawLine(interactCollider.bounds.center, interactColliders[0].transform.position, Color.red, 1);
            interactColliders[0].SendMessage("Interact", 1);
        }
    }
    // Update is called once per frame
    void Update()
    {
        // boost forward speed if sprinting
        controller.Move(moveInput.y * moveSpeed * Time.deltaTime * transform.forward);
        transform.Rotate(0, moveInput.x * Time.deltaTime * turnSpeed, 0);
    }
}
