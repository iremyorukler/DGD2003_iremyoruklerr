using UnityEngine;

public class YatakObjesi : MonoBehaviour
{
    public void Uyu()
    {
        PlayerEnergy oyuncu = FindFirstObjectByType<PlayerEnergy>();

        if (oyuncu != null)
        {
            oyuncu.EnerjiKazan(100f);
            Debug.Log("Uyudun ve enerjin tamamen doldu!");
        }
    }
}