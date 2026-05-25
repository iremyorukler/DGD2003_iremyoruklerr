using UnityEngine;
using TMPro;

public class TimeManager : MonoBehaviour
{
    [Header("Zaman Ayarları")]

    public float zamanHizi = 4.8f;
    public float baslangicSaati = 18f; 

    private float suAnkiZaman;
    private int suAnkiGun = 1;
    private bool oyunBitti = false;

    [Header("Arayüz (UI) Bağlantısı")]
    public TextMeshProUGUI zamanText;

    [Header("Gökyüzü ve Işık")]
    public Light gunesIsigi;

    void Start()
    {
        suAnkiZaman = baslangicSaati * 60f;
    }

    void Update()
    {

        if (oyunBitti) return;

        suAnkiZaman += Time.deltaTime * zamanHizi;

        if (suAnkiZaman >= 24f * 60f)
        {
            suAnkiZaman = 0f;
            suAnkiGun++;
        }
        if (suAnkiGun >= 3 && suAnkiZaman >= 18f * 60f)
        {
            OyunBitti();
        }

        ArayuzuGuncelle();
        GunesiDondur();
    }

    void ArayuzuGuncelle()
    {
        if (zamanText != null)
        {
            int saat = Mathf.FloorToInt(suAnkiZaman / 60f);
            int gercekDakika = Mathf.FloorToInt(suAnkiZaman % 60f);
            int gosterilenDakika = (gercekDakika / 10) * 10;

            string amPm = saat >= 12 ? "PM" : "AM";
            int gosterilenSaat = saat % 12;
            if (gosterilenSaat == 0) gosterilenSaat = 12;
            if (oyunBitti)
            {
                zamanText.text = "3      06.00 PM - OYUN BİTTİ!";
            }
            else
            {
                zamanText.text = string.Format("{0}      {1:00}.{2:00} {3}", suAnkiGun, gosterilenSaat, gosterilenDakika, amPm);
            }
        }
    }

    void GunesiDondur()
    {
        if (gunesIsigi != null)
        {
            float zamanYuzdesi = suAnkiZaman / (24f * 60f);
            float gunesAcisi = (zamanYuzdesi * 360f) - 90f;
            gunesIsigi.transform.localRotation = Quaternion.Euler(gunesAcisi, 170f, 0f);
        }
    }

    void OyunBitti()
    {
        oyunBitti = true;
        Time.timeScale = 0f; 
        Debug.Log("Süre doldu! 3. Gün saat 6.00 PM oldu ve oyun bitti.");

    }
}