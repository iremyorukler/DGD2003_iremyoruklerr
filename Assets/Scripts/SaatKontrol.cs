using UnityEngine;

public class SaatKontrol : MonoBehaviour
{
    [Header("Saat Görseli (UI)")]
    public GameObject saatPaneli;

    void Start()
    {
        if (saatPaneli != null)
        {
            saatPaneli.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (saatPaneli != null)
            {

                bool acikMi = saatPaneli.activeSelf;
                saatPaneli.SetActive(!acikMi);
            }
        }
    }
}