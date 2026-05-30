using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class GameUIManager : MonoBehaviour
{
    [Header("Economy & Tasks")]
    public int tokensCollected = 0;
    public int targetTokens = 5;
    public int currentMoney = 0;

    [Header("UI References")]
    public TextMeshProUGUI taskText;
    public TextMeshProUGUI moneyText;

    [Header("Events")]
    public UnityEvent OnMissionComplete;

    void Start()
    {
        UpdateUI();
    }

    public void AddToken()
    {
        tokensCollected++;

        if (tokensCollected >= targetTokens)
        {
            currentMoney += 5;

            if (taskText != null)
            {
                taskText.text = "Task Complete: Head to Camera Room!";
            }

            if (OnMissionComplete != null)
            {
                OnMissionComplete.Invoke();
            }
        }

        UpdateUI();
    }

    public void UpdateUI()
    {

        if (moneyText != null)
        {
            moneyText.text = "Balance: " + currentMoney + " TL";
        }
        else
        {
            Debug.LogWarning("DİKKAT: GameUIManager içindeki 'Money Text' kutusu boş!");
        }


        if (taskText != null)
        {
            if (tokensCollected < targetTokens)
            {
                taskText.text = "Find Game Tokens (" + tokensCollected + "/" + targetTokens + ")";
            }
        }
        else
        {
            Debug.LogWarning("DİKKAT: GameUIManager içindeki 'Task Text' kutusu boş!");
        }
    }
}