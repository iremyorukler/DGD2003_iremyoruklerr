using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    [Header("Çanta Kutucukları")]
    public Image[] slotIcons;

    [Header("Arka Plan Hafızası")]
    public string[] slotIcerikleri;
    public string seciliEsya = "";

    [Header("El Sistemi Bağlantısı")]
    public EldekiEsyaSistemi eldekiEsyaSistemi;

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

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) SecimiYapVeEleAl(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SecimiYapVeEleAl(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SecimiYapVeEleAl(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SecimiYapVeEleAl(3);
        if (Input.GetKeyDown(KeyCode.Alpha5)) SecimiYapVeEleAl(4);
        if (Input.GetKeyDown(KeyCode.Alpha6)) SecimiYapVeEleAl(5);
    }

    private void SecimiYapVeEleAl(int index)
    {
        if (index >= slotIcerikleri.Length || slotIcerikleri[index] == "")
        {
            seciliEsya = ""; 
            if (eldekiEsyaSistemi != null) eldekiEsyaSistemi.EsyayiGoster("");
            return;
        }


        seciliEsya = slotIcerikleri[index];

        if (eldekiEsyaSistemi != null)
        {
            eldekiEsyaSistemi.EsyayiGoster(seciliEsya);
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
                return;
            }
        }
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

                if (eldekiEsyaSistemi != null) eldekiEsyaSistemi.EsyayiGoster("");
                break;
            }
        }
    }
}