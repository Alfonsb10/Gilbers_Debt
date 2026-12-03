using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference control;
    [SerializeField] private float speed;
    [SerializeField] private float slipperinez; // How fast the character stops

    private float currentSpeedX;
    private float currentSpeedY;
   


    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        Movement();
    }
    void Movement()
    {
        //Makes the character move
        Vector2 input = control.action.ReadValue<Vector2>(); 
        input *= speed * Time.deltaTime;

        currentSpeedX = Mathf.Lerp(currentSpeedX, input.x, Time.deltaTime * slipperinez);
        currentSpeedY = Mathf.Lerp(currentSpeedY, input.y, Time.deltaTime * slipperinez);

        transform.Translate(currentSpeedX, currentSpeedY, 0);

    }
}
