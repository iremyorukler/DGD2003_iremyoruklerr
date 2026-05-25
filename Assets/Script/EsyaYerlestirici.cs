using UnityEngine;

public class EsyaYerlestirici : MonoBehaviour
{
    [Header("Hangi Eşya Buraya Konacak? (Örn: catan)")]
    public string beklenenEsyaIsmi;

    [Header("Standdaki Gizli Obje (Dönen model)")]
    public GameObject standdakiGizliObje;

    private InventoryManager envanter;

    void Start()
    {
        envanter = FindObjectOfType<InventoryManager>();
    }

    // Oyuncu E'ye basınca bu fonksiyon çalışacak
    public void PuluKoy()
    {
        if (envanter == null) return;

        if (envanter.seciliEsya.ToLower() == beklenenEsyaIsmi.ToLower())
        {
            if (standdakiGizliObje != null) standdakiGizliObje.SetActive(true);
            envanter.EsyayiKullanVeSil();
            Collider standFizigi = GetComponent<Collider>();
            if (standFizigi != null) standFizigi.enabled = false;

            Debug.Log("BAŞARILI: " + beklenenEsyaIsmi + " standa yerleştirildi!");
        }
        else
        {
            Debug.Log("UYARI: Yanlış eşya veya elin boş! Buraya " + beklenenEsyaIsmi + " konmalı.");
        }
    }
}