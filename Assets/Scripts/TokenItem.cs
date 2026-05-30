using UnityEngine;

public class TokenItem : MonoBehaviour
{
    [Header("Eşya Bilgileri")]
    public string itemName = "Token";
    public Sprite itemIcon;

    [Header("Ses Ayarları")]
    public AudioClip pulAlmaSesi;

    public void PuluTopla()
    {
        InventoryManager inventory = FindFirstObjectByType<InventoryManager>();

        if (inventory != null)
        {
            inventory.AddItem(itemName, itemIcon);

            if (pulAlmaSesi != null)
            {
                AudioSource.PlayClipAtPoint(pulAlmaSesi, transform.position);
            }

            Destroy(gameObject); 
        }
        else
        {
            Debug.LogError("Sahnedeki InventoryManager bulunamadı!");
        }
    }
}