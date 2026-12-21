using UnityEngine;

public class DemoScript : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public Item[] itemsToPickup;

    public void PickupItem(int id)
    {
        bool result = inventoryManager.AddItem(itemsToPickup[id]);
        if(result == true)
        {
            Debug.Log("Item Added");
        }
        else
        {
            Debug.Log("item dumped");
        }
    }

    public void GetSelectedItem()
    {
        Item recievedItem = inventoryManager.GetSelectedItem(true);
        if(recievedItem != null)
        {
            Debug.Log("Recieved Item" + recievedItem.name);
        }
        else
        {
            Debug.Log("No item recieved");
        }
    }
}
