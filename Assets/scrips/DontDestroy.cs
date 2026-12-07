using UnityEngine;

public class DontDestroy : MonoBehaviour
{
    public string objectID;
    private void Awake()
    {
        objectID = name + transform.position.ToString();
    }

    void Start()
    {
        for (int i = 0; i < Object.FindObjectsByType<DontDestroy>().Length; i++)
        {
            if (Object.FindObjectsByType<DontDestroy>()[i] != this)
            {
                if (Object.FindObjectsByType<DontDestroy>()[i].objectID == objectID)
                {
                    Destroy(gameObject);
                }
            }
            
        }
        
        DontDestroyOnLoad(gameObject);

    }

    
    void Update()
    {
        
    }
}
