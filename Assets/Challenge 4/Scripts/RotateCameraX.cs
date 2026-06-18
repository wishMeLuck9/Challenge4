using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RotateCameraX : MonoBehaviour
{
    private float speed = 200;
    public GameObject player;
    
    private PlayerControl_Actions controls;

    private float rotateValue;


    void Awake()
    {
        controls = new PlayerControl_Actions();
    }

    void OnEnable()
    {
        controls.Player.Rotate.Enable();
        controls.Player.Rotate.performed += ctx => rotateValue = ctx.ReadValue<float>();
        controls.Player.Rotate.canceled += ctx => rotateValue = 0f;
    }

    void OnDisable()
    {
        controls.Player.Rotate.Disable();
    }

    // Update is called once per frame
    void Update()
    {
    
        transform.Rotate(Vector3.up, rotateValue * speed * Time.deltaTime);

        transform.position = player.transform.position; // Move focal point with player

    }
}
