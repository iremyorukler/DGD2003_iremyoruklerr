using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    [Header("Çanta Kutucukları")]
    public Image[] slotIcons; 

    [Header("Arka Plan Hafızası")]
    public string[] slotIcerikleri;
    public string seciliEsya = "";

    void Start()
    {
        slotIcerikleri = new string[slotIcons.Length];

        for (int i = 0; i < slotIcons.Length; i++)
        {
            slotIcons[i].sprite = null;
            slotIcons[i].color = new Color(1, 1, 1, 0);
            slotIcerikleri[i] = "";
        }
    }
    public void AddItem(string itemName, Sprite itemIcon)
    {
        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (slotIcons[i].sprite == null)
            {
                slotIcons[i].sprite = itemIcon;
                slotIcons[i].color = new Color(1, 1, 1, 1); 
                slotIcerikleri[i] = itemName;

                Debug.Log(itemName + " çantaya eklendi!");
                return; 
            }
        }
    }
    public void SlotSec(int index)
    {
        if (slotIcerikleri[index] == "") return; 

        seciliEsya = slotIcerikleri[index];
        Debug.Log("Seçilen Eşya: " + seciliEsya + ". (Kutuya yerleştirmeye hazır)");
    }
    public void EsyayiKullanVeSil()
    {
        for (int i = 0; i < slotIcerikleri.Length; i++)
        {
            if (slotIcerikleri[i] == seciliEsya)
            {
                slotIcons[i].sprite = null;
                slotIcons[i].color = new Color(1, 1, 1, 0); 
                slotIcerikleri[i] = "";
                seciliEsya = "";
                break;
            }
        }
    }
}