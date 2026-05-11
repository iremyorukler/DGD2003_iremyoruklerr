using UnityEngine;

public class PuzzleKutusu : MonoBehaviour
{
    [Header("Bulmaca Ayarları")]
    public string istenenPulIsmi = "Cascadia Pul"; 

    [Header("Görseller")]
    public GameObject kutununUstundekiPulGorseli;

    void Start()
    {
        if (kutununUstundekiPulGorseli != null)
            kutununUstundekiPulGorseli.SetActive(false);
    }
    public void KutuyaDokun()
    {
        InventoryManager envanter = FindFirstObjectByType<InventoryManager>();

        if (envanter != null)
        {
            if (envanter.seciliEsya == istenenPulIsmi)
            {
                if (kutununUstundekiPulGorseli != null)
                    kutununUstundekiPulGorseli.SetActive(true);

                envanter.EsyayiKullanVeSil();
            }
            else
            {
                Debug.Log("Yanlış eşyayı seçtin veya elinde doğru eşya yok!");
            }
        }
    }
}