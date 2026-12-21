using UnityEngine;
using UnityEngine.Rendering.Universal;


[RequireComponent(typeof(Light2D))]
public class WorldLight : MonoBehaviour
{
    [SerializeField] private Gradient gradient;
    private Light2D light;
    static public GameClockManager gameClockManager;
    



    
    private void Awake()
    {
        light = GetComponent<Light2D>();
        
    }
    private void Start()
    {
        light = GetComponent<Light2D>();
    }


    void Update()
    {
        if (gameClockManager.isInBed)
        {
            //light = GetComponent<Light2D>();
            /*float Percentage = gameClockManager.elaspedTime/ gameClockManager.timeInADay;
            light.color = gradient.Evaluate(Percentage);*/
        }
        //light = GetComponent<Light2D>();
        float Percentage = gameClockManager.elaspedTime / gameClockManager.timeInADay;
        light.color = gradient.Evaluate(Percentage);
    }
}
