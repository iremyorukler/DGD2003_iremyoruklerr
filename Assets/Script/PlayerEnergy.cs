using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerEnergy : MonoBehaviour
{
    [Header("Enerji Ayarları")]
    public float currentEnergy = 100f;
    public float maxEnerji = 100f;

    [Header("Arayüz (Görsel) Bağlantıları")]
    public Image enerjiGorselUnitesi;
    public Sprite[] enerjiSpriteListesi;

    [Header("Para Ayarları")]
    public int para = 0;
    public TextMeshProUGUI paraText;

    void Start()
    {
        ArayuzuGuncelle();
    }

    void Update()
    {
        // Eğer enerjimiz 0'dan büyükse düşmeye devam etsin
        if (currentEnergy > 0)
        {
            // Karakter hareket ediyorsa (W, A, S, D veya ok tuşları)
            if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
            {
                // Shift'e basılıysa (Koşma - 5 oyun saatinde / 62.5 gerçek saniyede biter)
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    currentEnergy -= 1.6f * Time.deltaTime;
                }
                // Sadece yürüyorsa (Normal - 8 oyun saatinde / 100 gerçek saniyede biter)
                else
                {
                    currentEnergy -= 1.0f * Time.deltaTime;
                }
            }
        }
        else
        {
            currentEnergy = 0; // Enerji 0'ın altına düşmesin
        }

        // Her an arayüzdeki görselleri kontrol edip günceller
        ArayuzuGuncelle();
    }

    public void ArayuzuGuncelle()
    {
        if (enerjiGorselUnitesi != null && enerjiSpriteListesi.Length >= 5)
        {
            float enerjiYuzdesi = currentEnergy / maxEnerji;

            if (enerjiYuzdesi > 0.8f)
                enerjiGorselUnitesi.sprite = enerjiSpriteListesi[0];
            else if (enerjiYuzdesi > 0.6f)
                enerjiGorselUnitesi.sprite = enerjiSpriteListesi[1];
            else if (enerjiYuzdesi > 0.4f)
                enerjiGorselUnitesi.sprite = enerjiSpriteListesi[2];
            else if (enerjiYuzdesi > 0.2f)
                enerjiGorselUnitesi.sprite = enerjiSpriteListesi[3];
            else
                enerjiGorselUnitesi.sprite = enerjiSpriteListesi[4];
        }

        if (paraText != null)
            paraText.text = para.ToString() + " ₺";
    }

    public bool UseEnergy(float miktar)
    {
        if (currentEnergy >= miktar)
        {
            currentEnergy -= miktar;
            ArayuzuGuncelle();
            return true;
        }
        else
        {
            Debug.Log("Çok yorgunsun!");
            return false;
        }
    }

    public void ParaKazan(int miktar)
    {
        para += miktar;
        ArayuzuGuncelle();
    }

    public void EnerjiKazan(float miktar)
    {
        currentEnergy += miktar;
        if (currentEnergy > maxEnerji) currentEnergy = maxEnerji;
        ArayuzuGuncelle();
    }

    public bool ParaHarca(int miktar)
    {
        if (para >= miktar)
        {
            para -= miktar;
            ArayuzuGuncelle();
            return true;
        }
        else
        {
            Debug.Log("Paran yetersiz!");
            return false;
        }
    }
}