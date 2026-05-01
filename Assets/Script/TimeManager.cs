using UnityEngine;
using TMPro; 

public class TimeManager : MonoBehaviour
{
    [Header("UI Ayarları")]
    public TextMeshProUGUI clockText; 

    [Header("Zaman Ayarları")]
    private float timer = 0f;
    private int day = 1;      
    private int hour = 18;    
    private int minute = 0;   

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 0.5f)
        {
            minute++;
            timer = 0f;

            if (minute >= 60)
            {
                minute = 0;
                hour++;

                if (hour >= 24)
                {
                    hour = 0;
                    day++;
                }
            }

            UpdateClockUI();
        }
    }

    void UpdateClockUI()
    {
        int displayHour = hour % 12;
        if (displayHour == 0)
        {
            displayHour = 12;
        }
        string amPm = hour >= 12 ? "P.M." : "A.M.";
        string timeString = string.Format("{0:00}:{1:00} {2}", displayHour, minute, amPm);
        clockText.text = day + "      " + timeString; // 
    }
}