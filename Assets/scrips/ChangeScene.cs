
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static InteractPopupText;
public class GoInsideHouse : MonoBehaviour
{
    public static string PreviousScene;
    public string Go_to;
    [SerializeField] private InputActionReference interact;
    [SerializeField] private bool interactToEnterDoor = true;
    private bool playerInRange;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!interactToEnterDoor)
        if (collision.gameObject.tag == "Player")
        {
            PreviousScene = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(sceneName: Go_to);
        }
        if(interactToEnterDoor)
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
        }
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
            if (Go_to != null)
            {
                PreviousScene = SceneManager.GetActiveScene().name;
                SceneManager.LoadScene(sceneName: Go_to);
                Debug.Log("Changed scene");
            }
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
