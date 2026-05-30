using UnityEngine;

public class EsyaYerlestirici : MonoBehaviour
{
 
    public string beklenenEsyaIsmi;
    public GameObject standdakiGizliObje;

    [Header("Audio Settings")]
    public AudioClip placementSound; 

    private InventoryManager envanter;

    void Start()
    {
        envanter = FindFirstObjectByType<InventoryManager>();
    }

    public void PuluKoy()
    {
        if (envanter == null) return;

        if (envanter.seciliEsya.ToLower() == beklenenEsyaIsmi.ToLower())
        {
            if (standdakiGizliObje != null) standdakiGizliObje.SetActive(true);
            envanter.EsyayiKullanVeSil();

            Collider standFizigi = GetComponent<Collider>();
            if (standFizigi != null) standFizigi.enabled = false;
            if (TaskSistemi.Instance != null) TaskSistemi.Instance.FizikselGorevYapildi(1);
            if (placementSound != null)
            {
                AudioSource.PlayClipAtPoint(placementSound, transform.position);
            }

            Debug.Log("BAŞARILI: " + beklenenEsyaIsmi + " standa yerleştirildi!");
        }
        else
        {
            Debug.Log("UYARI: Yanlış eşya veya elin boş! Buraya " + beklenenEsyaIsmi + " konmalı.");
        }
    }
}