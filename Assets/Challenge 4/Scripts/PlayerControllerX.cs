using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    private Rigidbody playerRb;
    private float speed = 500;
    private GameObject focalPoint;

    private PlayerControl_Actions playerControlMove;
    private float moveValue;

    private ParticleSystem smokeParticle;
    private bool isForceApplied = false;
    private float addedForce = 20f;

    public bool hasPowerup;
    public GameObject powerupIndicator;
    public int powerUpDuration = 5;

    private float normalStrength = 10; // how hard to hit enemy without powerup
    private float powerupStrength = 25; // how hard to hit enemy with powerup

    

    void Awake()
    {
        playerControlMove = new PlayerControl_Actions();
        smokeParticle = GameObject.Find("Smoke_Particle").GetComponent<ParticleSystem>();
    }

    void OnEnable()
    {
        playerControlMove.Player.Enable();
        playerControlMove.Player.Move.performed += ctx => moveValue = ctx.ReadValue<float>();
        playerControlMove.Player.Move.canceled += ctx => moveValue =0f;
        playerControlMove.Player.Force.Enable();
        playerControlMove.Player.Force.performed += ForceApply;

    }

    void OnDisable()
    {
        playerControlMove.Player.Move.Disable();
        playerControlMove.Player.Force.performed -= ForceApply;
        playerControlMove.Player.Force.Disable();
    }

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
    }

    void Update()
    {
        
        playerRb.AddForce(focalPoint.transform.forward * moveValue * speed * Time.deltaTime); 

        // Set powerup indicator position to beneath player
        powerupIndicator.transform.position = transform.position + new Vector3(0, -0.6f, 0);

    }

    // If Player collides with powerup, activate powerup
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
            hasPowerup = true;
            powerupIndicator.SetActive(true);
            StartCoroutine(PowerupCooldown()); 
        }
    }

    // Coroutine to count down powerup duration
    IEnumerator PowerupCooldown()
    {
        yield return new WaitForSeconds(powerUpDuration);
        hasPowerup = false;
        powerupIndicator.SetActive(false);
    }

    // If Player collides with enemy
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Rigidbody enemyRigidbody = other.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer =  other.gameObject.transform.position - transform.position;
           
            if (hasPowerup) // if have powerup hit enemy with powerup force
            {
                enemyRigidbody.AddForce(awayFromPlayer * powerupStrength, ForceMode.Impulse);
            }
            else if (isForceApplied)
            {
                enemyRigidbody.AddForce(awayFromPlayer * addedForce, ForceMode.Impulse);
            }
            else // if no powerup, hit enemy with normal strength 
            {
                enemyRigidbody.AddForce(awayFromPlayer * normalStrength, ForceMode.Impulse);
            }


        }
    }

    private void ForceApply(InputAction.CallbackContext contect)
    {
        isForceApplied = true;
        smokeParticle.Play();
    }



}
