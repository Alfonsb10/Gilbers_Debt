using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputsCustom : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject mainInvGroup;
    public TileManager tileManager;
   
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

    public void ToHoe(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Debug.Log("hoeing");
            Vector3Int position = new Vector3Int((int)transform.position.x, (int)transform.position.y, 0);

            if (tileManager.isInteractable(position) == true)
            {
                Debug.Log("Tile is interactable");
            }
        }
    }
}
