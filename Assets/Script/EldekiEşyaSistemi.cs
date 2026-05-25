using UnityEngine;

public class EldekiEsyaSistemi : MonoBehaviour
{
    [Header("Eldeki Hazır Objeler (Sahnede gizli olanlar)")]
    public GameObject[] eldekiObjeler;

    public void EsyayiGoster(string arananIsim)
    {
        foreach (GameObject obje in eldekiObjeler)
        {
            if (obje != null) obje.SetActive(false);
        }

        if (string.IsNullOrEmpty(arananIsim)) return;
        foreach (GameObject obje in eldekiObjeler)
        {
            if (obje != null && obje.name.ToLower() == arananIsim.ToLower())
            {
                obje.SetActive(true); 
                break; 
            }
        }
    }
}