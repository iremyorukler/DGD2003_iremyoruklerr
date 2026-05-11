using UnityEngine;
using TMPro;

public class TimeManager : MonoBehaviour
{
    [Header("Zaman Ayarları")]
    public float zamanHizi = 60f;
    public float baslangicSaati = 18.8f;

    private float suAnkiZaman;
    private int suAnkiGun = 1;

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
        suAnkiZaman += Time.deltaTime * zamanHizi;

        if (suAnkiZaman >= 24f * 60f)
        {
            suAnkiZaman = 0f;
            suAnkiGun++;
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
            int gosterilenDakika = (gercekDakika / 30) * 30;

            string amPm = saat >= 12 ? "PM" : "AM";
            int gosterilenSaat = saat % 12;
            if (gosterilenSaat == 0) gosterilenSaat = 12;
            zamanText.text = string.Format("{0}      {1:00}.{2:00} {3}", suAnkiGun, gosterilenSaat, gosterilenDakika, amPm);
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
}