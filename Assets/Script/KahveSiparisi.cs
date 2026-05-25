using UnityEngine;

public class KahveSiparisi : MonoBehaviour
{
    [Header("Dükkan Ayarları")]
    public int kahveFiyati = 15;
    public float verdigiEnerji = 35f;

    public void KahveSatinal()
    {
        PlayerEnergy oyuncu = FindFirstObjectByType<PlayerEnergy>();

        if (oyuncu != null)
        {
            if (oyuncu.ParaHarca(kahveFiyati))
            {
                oyuncu.EnerjiKazan(verdigiEnerji);
                Debug.Log("Kahve alındı! Enerji yüklendi.");
            }
        }
    }
}