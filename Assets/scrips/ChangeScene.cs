
using UnityEngine;
using UnityEngine.SceneManagement;
public class GoInsideHouse : MonoBehaviour
{
    public static string PreviousScene;
    public string Go_to;  

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            PreviousScene = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(sceneName: Go_to);
        }
    }
}
