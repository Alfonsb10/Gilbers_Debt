using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputsCustom : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject mainInvGroup;
   
    private bool inventoryOpen = false;

    private void Start()
    {
        mainInvGroup.SetActive(false);
    }


    public void OpenInventory(InputAction.CallbackContext context)
    {
        
        if (context.started)
        {
            
            
            if (inventoryOpen == false)
            {
                Debug.Log("close");
                mainInvGroup.SetActive(true);
                inventoryOpen = true;
                Time.timeScale = 0f;

            }
            else 
            {
                Debug.Log("open");
                mainInvGroup.SetActive(false);
                inventoryOpen =false;
                Time.timeScale = 1f;

            }

        }
    }
}
