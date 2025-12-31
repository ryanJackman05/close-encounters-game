using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public enum EnemyState { Idle, Pursuit, Grab, Stagger}
    public EnemyState currentState = 0;

    public float speed, grabCooldown;
    private float grabTimer;
    
    public NavMeshAgent agent;
    public Animator animator; // the animator of the model
    public BoxCollider grabCollider;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // cooldowns
        if(grabTimer>0) grabTimer -= Time.deltaTime;
        
        
        if (currentState == EnemyState.Pursuit)
        {
            if (agent.remainingDistance < 1 && grabTimer <= 0) // has the enemy reached the player?
            {
                Grab();
            }
            agent.SetDestination(GameManager.player.transform.position); // todo correct movement/rotation to behave as tank controls
        }
    }

    void Grab()
    {
        grabCollider.enabled = true; // todo change to be controlled by animation
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            //animator.SetTrigger("Grab");
            print("Player grabbed by "+gameObject.name);
            if (other.GetComponent<PlayerController>().Grab(this)) // player will handle grab logic
            {
                grabCollider.enabled = false;
                grabTimer = grabCooldown;
            }
        }
        
    }
}
