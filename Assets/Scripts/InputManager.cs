using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;
    private PlayerInput.OnFootActions onFoot;

    private PlayerMotor motor;
    private PlayerLook look;
    private PlayerInteraction interaction;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        playerInput = new PlayerInput();
        
        onFoot = playerInput.OnFoot;
        
        motor = GetComponent<PlayerMotor>();
        look = GetComponent<PlayerLook>();
        interaction = GetComponent<PlayerInteraction>();


    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //Tell the playermotor to move using the value from our movement action
        motor.ProcessMove(onFoot.Movement.ReadValue<Vector2>());
    }

    void Update()
    {
        if (onFoot.Interact.WasPressedThisFrame())
        {
            interaction.StartInteraction();
        }

        if (onFoot.Interact.WasReleasedThisFrame())
        {
            interaction.StopInteraction();
        }

        if (onFoot.UnlockCursor.WasPressedThisFrame())
        {
            look.UnlockCursor();
        }

        if (onFoot.LockCursor.WasPressedThisFrame())
        {
            look.LockCursor();
        }
    }

    private void LateUpdate()
    {
        look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
    }

    private void OnEnable()
    {
        onFoot.Enable();
    }

    private void OnDisable()
    {
        onFoot.Disable();
    }
}
