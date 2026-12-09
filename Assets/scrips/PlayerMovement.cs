using System;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference control;
    [SerializeField] private float speed;
    [SerializeField] private float slipperinez; // How fast the character stops

    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer flip;

    Vector2 direction;

    private float currentSpeedX;
    private float currentSpeedY;
   
    void Start()
    {
        GameClockManager.playerMovement = this;
    }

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
        WalkingAnimation(input);

        input *= speed * Time.deltaTime;

        currentSpeedX = Mathf.Lerp(currentSpeedX, input.x, Time.deltaTime * slipperinez);
        currentSpeedY = Mathf.Lerp(currentSpeedY, input.y, Time.deltaTime * slipperinez);

        transform.Translate(currentSpeedX, currentSpeedY, 0);

    }

    void WalkingAnimation(Vector2 inputs)
    {
        

        if (inputs != Vector2.zero)
        {
           
            if (direction.x > 0)
            {
                flip.flipX = true;
            }
            else if(direction.x < 0) 
            {
                flip.flipX = false;
            }

            direction = inputs;
            if (direction.y != 0)
            {
               
                animator.SetFloat("directionY", direction.y);
            }

            if(direction.x !=0)
            {
                animator.SetFloat("directionY", 0);
                animator.SetBool("directionX", true);
               
                
               
            }
        }
        
       

       


    }
}
