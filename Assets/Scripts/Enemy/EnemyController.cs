using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public enum EnemyState { Idle, Pursuit, Grab, Stagger}
    public EnemyState currentState = 0;

    public float speed;
    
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
        if (currentState == EnemyState.Pursuit)
        {
            if (agent.isStopped) // has the enemy reached the player?
            {
                Grab();
            }
            agent.SetDestination(GameManager.player.transform.position); // todo correct movement/rotation to behave as tank controls
        }
    }

    void Grab()
    {
        grabCollider.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            //animator.SetTrigger("Grab");
            print("Player grabbed by: ");
            other.gameObject.SendMessage("Grab", this, SendMessageOptions.RequireReceiver); // player will handle grab logic
            grabCollider.enabled = false;
        }
        
    }
}
