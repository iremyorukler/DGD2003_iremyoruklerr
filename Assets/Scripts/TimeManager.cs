using UnityEngine;
using TMPro;

public class TimeManager : MonoBehaviour
{
    [Header("Zaman Ayarları")]
    public float zamanCarpani = 60f;
    public int gun = 1;
    public int saat = 8; 
    public float dakika = 0f;

    [Header("UI Bağlantıları")]
    public TextMeshProUGUI saatText; 

    void Update()
    {
        ZamaniAkit();
        EkranaYazdir();
    }

    private void ZamaniAkit()
    {
        dakika += Time.deltaTime * zamanCarpani;

        if (dakika >= 60f)
        {
            dakika = 0f;
            saat++;

            if (saat >= 24)
            {
                saat = 0;
                gun++;
            }
        }
    }

    private void EkranaYazdir()
    {
        if (saatText != null)
        {
            saatText.text = "Gün: " + gun + " | " + saat.ToString("00") + ":" + Mathf.FloorToInt(dakika).ToString("00");
        }
    }

    public void SaatIlerlet(int eklenecekSaat)
    {
        saat += eklenecekSaat;

        if (saat >= 24)
        {
            saat -= 24;
            gun++;
        }

        EkranaYazdir();
    }
}