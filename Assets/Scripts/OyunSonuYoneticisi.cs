using UnityEngine;

public class OyunSonuYonetici : MonoBehaviour
{
    [Header("Masalardaki 3D Pullar (Gizli Modeller)")]
    public GameObject[] masadakiPullar;

    [Header("Arayüz")]
    public GameObject youWinPanel;

    private bool oyunBittiMi = false;

    void Update()
    {
        if (oyunBittiMi) return;

        int ekrandakiPulSayisi = 0;

        foreach (GameObject pul in masadakiPullar)
        {
            if (pul != null && pul.activeSelf)
            {
                ekrandakiPulSayisi++;
            }
        }

        if (ekrandakiPulSayisi >= masadakiPullar.Length && masadakiPullar.Length > 0)
        {
            oyunBittiMi = true;
            KazanmaEkraniniGoster();
        }
    }

    private void KazanmaEkraniniGoster()
    {
        if (youWinPanel != null)
        {
            youWinPanel.SetActive(true);
        }
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Debug.Log("TEBRİKLER! BÜTÜN PULLAR YERLEŞTİ VE OYUN BİTTİ!");
    }
}