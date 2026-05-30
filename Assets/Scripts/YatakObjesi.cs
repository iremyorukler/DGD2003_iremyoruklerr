using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class YatakObjesi : MonoBehaviour
{
    [Header("Karanlık Ekran Ayarları")]
    public Image siyahEkran;
    public float kararmaHizi = 1.5f;

    private bool uyuyorMu = false;

    public void Uyu()
    {
        if (!uyuyorMu)
        {
            StartCoroutine(UykuEfekti());
        }
    }

    private IEnumerator UykuEfekti()
    {
        uyuyorMu = true; 

        if (siyahEkran == null)
        {
            Debug.LogWarning("DİKKAT: YatakObjesi'nde Siyah Ekran boş! Görselsiz uyundu.");
            EnerjiVeZamanGuncelle();
            uyuyorMu = false;
            yield break;
        }

        siyahEkran.gameObject.SetActive(true);

        float alpha = 0f;
        while (alpha < 1f)
        {
            alpha += Time.deltaTime / kararmaHizi;
            siyahEkran.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }

        EnerjiVeZamanGuncelle();

        yield return new WaitForSeconds(1.5f);

        while (alpha > 0f)
        {
            alpha -= Time.deltaTime / kararmaHizi;
            siyahEkran.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }

        siyahEkran.gameObject.SetActive(false);
    }

    private void EnerjiVeZamanGuncelle()
    {
        PlayerEnergy oyuncu = FindFirstObjectByType<PlayerEnergy>();
        if (oyuncu != null)
        {
            oyuncu.EnerjiKazan(100f);
        }

        TimeManager zamanSistemi = FindFirstObjectByType<TimeManager>();
        if (zamanSistemi != null)
        {
            zamanSistemi.SaatIlerlet(2); 
            Debug.Log("SİSTEM: Uyku başarılı. Enerji doldu, zaman 2 saat ileri alındı.");
        }
        else
        {
            Debug.LogWarning("DİKKAT: Sahnede TimeManager kodu bulunamadığı için saat atlanamadı!");
        }
    }
}