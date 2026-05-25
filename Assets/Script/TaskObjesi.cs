using UnityEngine;

public class TaskObjesi : MonoBehaviour
{
    [Header("Görev Ödülleri ve Bedelleri")]
    public string görevAdi = "Kodlama Ödevi";
    public float harcanacakEnerji = 20f;
    public int kazanilacakPara = 50;

    public void GöreviYap()
    {
        PlayerEnergy oyuncu = FindFirstObjectByType<PlayerEnergy>();

        if (oyuncu != null)
        {
            if (oyuncu.UseEnergy(harcanacakEnerji))
            {
                oyuncu.ParaKazan(kazanilacakPara);
                Debug.Log(görevAdi + " tamamlandı! +" + kazanilacakPara + "₺");
            }
        }
    }
}