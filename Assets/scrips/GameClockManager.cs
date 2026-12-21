using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
public class GameClockManager : MonoBehaviour
{
    [Header("Clock UI")]
    [SerializeField] private TMP_Text clockText;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text monthText;
    [Space(9)]
    public float elaspedTime;
    [SerializeField] public float sleepDuration = 3f;
    [SerializeField] private float FadeBackTime = 0.5f;


    [Space(9)]
    [SerializeField] private bool pauseTime;
     public bool isInBed = false;
    
    [Header("Time in a day in seconds (86400 = 1 day)")]
    [SerializeField] public float timeInADay = 86400f;

    [Header("Time")]
    [SerializeField] private float timeScale;
    [SerializeField] public float StartHour;
    [Header("Current Date, 1 to 28")]
    [SerializeField] private float currentDay = 1;
    [Header("Current Season, 0 to 3")]
    [SerializeField] private int currentMonth = 0;
    private string[] seasons = { "Spring", "Summer", "Fall", "Winter" };

    [Header("Current year, 1 and up")]
    [SerializeField] private float currentYear = 1;

    
    private float sleepStartTime;
    private float sleepTimer;

    static public PlayerMovement playerMovement;


    //sleep go to black :
    private GameObject Fade;
    private Image FadeImage;
    private float FadeElapsed = 0;


    private void Start()
    {
        elaspedTime = StartHour * 3600f;

        WorldLight.gameClockManager = this;

        Fade = GameObject.FindWithTag("FadeToBlackImage");
        FadeImage = Fade.GetComponent<Image>();

        
    }

    private void Update()
    {
        if (WorldLight.gameClockManager == null)
        {
            WorldLight.gameClockManager = this;
        }
        
        if (!pauseTime)
        {
            if (isInBed)
            {
                playerMovement.enabled = false;

                sleepTimer += Time.deltaTime;
                float t = Mathf.Clamp01(sleepDuration > 0f ? sleepTimer / sleepDuration : 1f);
                elaspedTime = Mathf.Lerp(sleepStartTime, timeInADay, t);
                
            }
            else
            {
                elaspedTime += Time.deltaTime * timeScale;
            }
            if (elaspedTime >= timeInADay)
            {
                KnockOut();
            }

            UpdateClockUI();
        }
        
        
    }
    public void StartSleep()
    {
        if (isInBed) return;

        isInBed = true; 
        sleepStartTime = elaspedTime;
        sleepTimer = 0f;
    }
    void UpdateClockUI()
    {

        

        int hours = Mathf.FloorToInt(elaspedTime / 3600f);
        int minutes = Mathf.FloorToInt((elaspedTime - hours * 3600f) / 60f);
        int seconds = Mathf.FloorToInt(((elaspedTime - hours * 3600f) - minutes *60));

        string clockString = string.Format("{0:00}:{1:00}", hours, minutes/*, seconds*/); //":{2:00}" -- seconds if needed
        clockText.text = clockString;

        string dayString = string.Format("Day: {0}", currentDay);    
        dayText.text = dayString;

        string monthString = string.Format("{0}", seasons[currentMonth]);
        monthText.text = monthString;

        /*int days = Mathf.FloorToInt(elaspedTime / 86400f);
        int hours = Mathf.FloorToInt((elaspedTime - days * 86400f) / 3600f);
        int minutes = Mathf.FloorToInt(((elaspedTime - days * 86400f) - hours * 3600f) / 60f);
        int seconds = Mathf.FloorToInt(((elaspedTime - days * 86400f) - hours * 3600f) - minutes/ 60f); */



        /*string dayString = string.Format("{0}", days);
        dayText.text = dayString;

        string monthString = string.Format("{0}", month);
        monthText.text = monthString;*/


        /* Debug.Log(dayString);
         Debug.Log(string.Format("{0:00}:{1:00}:{2:00}", hours, minutes, seconds));*/
    }
    void KnockOut()
    {
        if (!isInBed)
        {
            Debug.Log("KnockedOut");
            // We add debuff for falling asleep on the floor insted of in the bed
        }

        AdvanceDay();
    }   
    void AdvanceDay()
    {

        /*Color color = FadeImage.color;
        color.a = 0;
        FadeImage.color = color;*/
        StartCoroutine(AlphaChangeBack());

        GameObject AnimationOff = GameObject.FindWithTag("PlayerAnimation");
        //AnimationOff.SetActive(true);
        var Anim = AnimationOff.GetComponent<Animator>();
        Anim.enabled = true;


        isInBed = false;
        sleepTimer = 0f;
        playerMovement.enabled = true;
        currentDay += 1;
        if (currentDay > 28 && currentMonth < 3)
        {
            currentMonth += 1;
            currentDay = 1;
        } else if (currentDay > 28 && currentMonth >= 3)
        {
            currentMonth = 0;
            currentDay = 1;
            currentYear += 1;
        }

        

            elaspedTime = StartHour * 3600f;
        
    }
    private IEnumerator AlphaChangeBack()
    {
        FadeElapsed = 0;
        while (FadeElapsed < FadeBackTime)
        {
            Color color = FadeImage.color;
            //color.a = 0;

            FadeElapsed += Time.deltaTime;
            float x = FadeElapsed / FadeBackTime;
            color.a = 1 - x;

            FadeImage.color = color;


        yield return null;
        }
        
    }
}