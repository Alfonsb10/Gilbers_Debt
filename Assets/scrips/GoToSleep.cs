using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GoToSleep : MonoBehaviour
{
    private GameClockManager clockManager;
    [SerializeField] private InputActionReference interact;
    private bool playerInRange;


    // Fade to black when sleeping thingy:

    private float elapsedTime = 0;
    private float FadeTime;
    private GameObject Fade;
    private Image FadeImage;
    

    private void Awake()
    {
        clockManager = Object.FindAnyObjectByType<GameClockManager>();

        FadeTime = clockManager.sleepDuration;


        Fade = GameObject.FindWithTag("FadeToBlackImage");
        FadeImage = Fade.GetComponent<Image>();

    }
    private void OnEnable()
    {
        if (interact != null && interact.action != null)
        {
            interact.action.Enable();
        }
    }
    private void OnDisable()
    {
        if (interact != null && interact.action != null)
        {
            interact.action.Disable();
        }
    }
    private void Update()
    {
        if (!playerInRange || interact == null || interact.action == null)
            return;

        if (interact.action.WasPressedThisFrame())
        {
            if (clockManager != null)
            {
                clockManager.StartSleep();

                /* while (elapsedTime < FadeTime)
                {
                    Color color = FadeImage.color;

                    elapsedTime += Time.deltaTime;
                    color.a = elapsedTime / FadeTime;


                    FadeImage.color = color;
                    StartCoroutine(WhatCall());
                }*/

                StartCoroutine(AlphaCHange());

                Debug.Log("Sleepd");
            }
        }

    }
    private IEnumerator AlphaCHange()
    {
        elapsedTime = 0;
        GameObject AnimationOff = GameObject.FindWithTag("PlayerAnimation");
        //AnimationOff.SetActive(false);

        var Anim = AnimationOff.GetComponent<Animator>();
        Anim.enabled = false;

        while (elapsedTime < FadeTime)
        {
            Color color = FadeImage.color;

            elapsedTime += Time.deltaTime;
            color.a = elapsedTime / FadeTime;


            FadeImage.color = color;
            yield return null;
        }
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
        }
        
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) 
        {
            playerInRange = false;
        }
    }
}


