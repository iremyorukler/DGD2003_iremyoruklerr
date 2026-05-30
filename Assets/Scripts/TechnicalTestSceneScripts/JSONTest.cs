using UnityEngine;
using System.IO;
[System.Serializable]
public class OyuncuVerisi
{
    public string oyuncuAdi = "Irem";
    public int kazanilanPara = 150;
}

public class JSONTest : MonoBehaviour
{
    string dosyaYolu;

    void Start()
    {
        dosyaYolu = Application.persistentDataPath + "/testKayit.json";
        Debug.Log("JSON Dosyası Yolu: " + dosyaYolu);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S)) Kaydet();

        // L tuşuna basınca Yükle
        if (Input.GetKeyDown(KeyCode.L)) Yukle();
    }

    void Kaydet()
    {
        OyuncuVerisi veri = new OyuncuVerisi();
        string json = JsonUtility.ToJson(veri);
        File.WriteAllText(dosyaYolu, json);
        Debug.Log("<color=green>JSON BAŞARIYLA KAYDEDİLDİ:</color> " + json);
    }

    void Yukle()
    {
        if (File.Exists(dosyaYolu))
        {
            string json = File.ReadAllText(dosyaYolu);
            OyuncuVerisi veri = JsonUtility.FromJson<OyuncuVerisi>(json); 
            Debug.Log("<color=cyan>JSON YÜKLENDİ.</color> İsim: " + veri.oyuncuAdi + " | Para: " + veri.kazanilanPara);
        }
        else
        {
            Debug.LogWarning("Kaydedilmiş JSON dosyası bulunamadı! Önce S'ye basıp kaydedin.");
        }
    }
}