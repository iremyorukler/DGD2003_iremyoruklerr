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
        // GÜVENLİK DUVARI: Eğer Inspector panelinde maxEnerji 0 veya eksi girildiyse kodu koru
        if (maxEnerji <= 0)
        {
            Debug.LogWarning("[ENERJİ UYARISI]: Inspector'da Max Enerji 0 veya hatalı girilmiş! Kod bunu otomatik olarak 100'e eşitledi.");
            maxEnerji = 100f;
        }

        // Oyun başlarken enerjiyi mutlaka tam kapasiteye eşitle
        currentEnergy = maxEnerji;

        ArayuzuGuncelle();
        Debug.Log($"[Enerji Sistemi Başlatıldı]: Oyun {currentEnergy} enerji ile başladı.");
    }

    void Update()
    {
        if (currentEnergy > 0)
        {
            // Oyuncu hareket tuşlarına basıyorsa (W,A,S,D veya Yön Tuşları)
            if (Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0)
            {
                float harcanacakMiktar = 0f;

                if (Input.GetKey(KeyCode.LeftShift))
                {
                    // Koşma: Saniyede sadece 0.5 enerji gider (10 dakikalık oyun için ideal)
                    harcanacakMiktar = 0.5f * Time.deltaTime;
                }
                else
                {
                    // Yürüme: Saniyede sadece 0.3 enerji gider (10 dakikalık oyun için ideal)
                    harcanacakMiktar = 0.3f * Time.deltaTime;
                }

                currentEnergy -= harcanacakMiktar;

                // DENETLEME LOGU: Sol alttaki Konsoldan enerjinin tam olarak kaçar kaçar düştüğünü anlık gör
                Debug.Log($"[Enerji Azalıyor] Durum: {currentEnergy:F2} / {maxEnerji}");
            }
        }
        else
        {
            currentEnergy = 0;
        }

        ArayuzuGuncelle();
    }

    public void ArayuzuGuncelle()
    {
        // UI elemanlarının ve resim listesinin tam yüklendiğinden emin ol
        if (enerjiGorselUnitesi != null && enerjiSpriteListesi != null && enerjiSpriteListesi.Length >= 5)
        {
            // Güvenli yüzde hesabı (Sıfıra bölünme çökmesini engeller)
            float enerjiYuzdesi = maxEnerji > 0 ? (currentEnergy / maxEnerji) : 0f;

            if (enerjiYuzdesi > 0.8f)
                enerjiGorselUnitesi.sprite = enerjiSpriteListesi[0]; // Tam Dolu Görseli
            else if (enerjiYuzdesi > 0.6f)
                enerjiGorselUnitesi.sprite = enerjiSpriteListesi[1];
            else if (enerjiYuzdesi > 0.4f)
                enerjiGorselUnitesi.sprite = enerjiSpriteListesi[2];
            else if (enerjiYuzdesi > 0.2f)
                enerjiGorselUnitesi.sprite = enerjiSpriteListesi[3];
            else
                enerjiGorselUnitesi.sprite = enerjiSpriteListesi[4]; // Bomboş Görseli
        }

        if (paraText != null)
            paraText.text = para.ToString() + "tl";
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