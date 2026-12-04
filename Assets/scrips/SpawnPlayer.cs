using Unity.Collections;
using Unity.Tutorials.Editor;
using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    [SerializeField] private GameObject Player;
    [SerializeField] private Vector3 SpawnPoint;

    void Start()
    {
        if(GoInsideHouse.PreviousScene == GetComponent<GoInsideHouse>().Go_to) 
        {
            GoInsideHouse.PreviousScene = null;
            Vector3 SpawnPosition = transform.position - SpawnPoint;

            GameObject existingPlayer = GameObject.FindGameObjectWithTag("Player");

            if (existingPlayer != null)
            {
                Destroy(existingPlayer);
            }
            Instantiate(Player, SpawnPosition, Quaternion.identity);
            
        }

    }

}
