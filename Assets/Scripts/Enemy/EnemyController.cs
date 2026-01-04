using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class EnemyController : MonoBehaviour
{
    public enum EnemyState { Idle, Pursuit, Grab, Stagger, Dead}
    public EnemyState state = 0;

    public int damage /* damage per impact attack*/, 
        grabDamage /*damage per grab tick*/, 
        grabStamina /*how many seconds the zombie will be attacking for*/;

    public float speed,
        grabCooldown, 
        grabDamageInterval, 
        stunResistance /*enemy's resilience to being stunned on hit. 0 is no resistance, 1f is max*/;
    
    private float grabCooldownTimer,
        grabDamageTimer,
        stunMultiplier = 1f;
    
    LayerMask playerMask;
    
    public NavMeshAgent agent;
    public Animator animator; // the animator of the model
    public BoxCollider grabCollider;
    public Collider bodyCollider;
    // Start is called before the first frame update
    void Start()
    {
        stunMultiplier = 1 - Mathf.Clamp(stunResistance, 0f, 1f);
        playerMask = LayerMask.GetMask("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if(state==EnemyState.Dead)
        // cooldowns
        if(grabCooldownTimer>0) grabCooldownTimer -= Time.deltaTime;
        if(grabDamageTimer>0) grabDamageTimer -= Time.deltaTime;
        
        switch (state)
        {
            case EnemyState.Idle : {
                // todo
                // check in front for player
                // pursue if player found
                break;
            }
            case EnemyState.Pursuit : {
                if (agent.remainingDistance < 1 && grabCooldownTimer <= 0) // has the enemy reached the player?
                {
                    Grab();
                }
                agent.SetDestination(GameManager.player.transform.position); // todo correct movement/rotation to behave as tank controls
                break;
            }
            case EnemyState.Grab : {
                if (grabDamageTimer <= 0)
                {
                    GrabAttack();
                    grabDamageTimer = grabDamageInterval;
                }
                break;
            }
            case EnemyState.Stagger : {
                if (animator.GetCurrentAnimatorStateInfo(0).IsName("Idle")) // is the enemy back to idle yet?
                {
                    state = EnemyState.Idle;
                }
                break;
            }
        }
        
    }

    void Grab()
    {
        grabCollider.enabled = true; // todo change to be controlled by animation
    }
    void GrabAttack() // deal damage to grabbed enemy
    {
        Collider[] colliders = Physics.OverlapBox(transform.position + transform.forward, Vector3.one / 2,
            transform.rotation, playerMask.value);
        foreach (Collider collider in colliders)
        {
            if (collider.tag == "Player")
            {
                collider.gameObject.GetComponent<PlayerHealth>().Damage(grabDamage);
                // todo play blood effect and bite sound
            }
        }
    }
    public void Stun() // used to make enemy recoil from attacks and from grab escapes
    {
        animator.SetTrigger("Stun");
        state = EnemyState.Stagger;
    }

    public void Hit(float stunCoefficient)
    {
        float r = Random.Range(0f, 1f);
        float stunChance = stunCoefficient * stunMultiplier;

        if (r < stunChance)
        {
            Stun();
        }
        else
        {
            // basic hit animation
            // todo blood particle
        }
    }

    public void Die() // called by Entity.SendMessage
    {
        grabCollider.enabled = false; // prevent unwanted grabs
        bodyCollider.enabled = false; // become floor prop
        agent.isStopped = true; // stop all navigation
        animator.SetTrigger("Die"); // transition immediately to death
        state = EnemyState.Dead; // prevent further action
        RoomManager.Instance.MarkEnemyKilled(gameObject.scene.name, name); // prevent respawn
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
                state = EnemyState.Grab;
                grabCooldownTimer = grabCooldown;
            }
        }
        
    }
}
