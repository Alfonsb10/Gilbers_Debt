using UnityEngine;
using UnityEngine.InputSystem;

public class GoToSleep : MonoBehaviour
{
    private GameClockManager clockManager;
    [SerializeField] private InputActionReference interact;
    private bool playerInRange;
    private float normalTimeSpeed;
    
    private void Awake()
    {
        clockManager = Object.FindAnyObjectByType<GameClockManager>();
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
                Debug.Log("Sleepd");
            }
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


