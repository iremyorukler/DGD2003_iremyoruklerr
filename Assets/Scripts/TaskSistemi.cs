using UnityEngine;
using TMPro;

public class TaskSistemi : MonoBehaviour
{
    public static TaskSistemi Instance;

    [Header("UI Panelleri")]
    public GameObject taskPaneli;

    [Header("Görev Yazıları")]
    public TextMeshProUGUI taskText1;
    public TextMeshProUGUI taskText2;

    private PlayerEnergy playerEnergy;
    private string[] gorevListesi = {
        "Find a Token",
        "Place a Token",
        "Talk to NPC",
        "Get Coffee",
        "Sleep"
    };

    private int aktifGorev1 = -1;
    private int aktifGorev2 = -1;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        playerEnergy = FindFirstObjectByType<PlayerEnergy>();

        if (taskPaneli != null) taskPaneli.SetActive(false);
        YeniGorevAta(1);
        YeniGorevAta(2);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            if (taskPaneli == null) return;

            bool suAnAcikMi = taskPaneli.activeSelf;
            taskPaneli.SetActive(!suAnAcikMi);

            if (taskPaneli.activeSelf)
            {
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }

    void YeniGorevAta(int kacinciSira)
    {
        int yeniGorev = Random.Range(0, gorevListesi.Length);

        if (kacinciSira == 1)
        {
            while (yeniGorev == aktifGorev2) yeniGorev = Random.Range(0, gorevListesi.Length);
            aktifGorev1 = yeniGorev;
            if (taskText1 != null) taskText1.text = gorevListesi[aktifGorev1];
        }
        else if (kacinciSira == 2)
        {
            while (yeniGorev == aktifGorev1) yeniGorev = Random.Range(0, gorevListesi.Length);
            aktifGorev2 = yeniGorev;
            if (taskText2 != null) taskText2.text = gorevListesi[aktifGorev2];
        }
    }

    public void FizikselGorevYapildi(int yapilanGorevID)
    {
        Debug.Log("--- TASK KONTROL BAŞLADI ---");
        Debug.Log("Gelen Eylem ID: " + yapilanGorevID);
        Debug.Log("Tahtadaki Aktif Görevler -> Task1 ID: " + aktifGorev1 + " | Task2 ID: " + aktifGorev2);

        bool gorevVarmis = false;

        if (aktifGorev1 == yapilanGorevID)
        {
            Debug.Log("SONUÇ: Eşleşme bulundu! 1. satırdaki görev tamamlandı.");
            YeniGorevAta(1);
            gorevVarmis = true;
        }
        else if (aktifGorev2 == yapilanGorevID)
        {
            Debug.Log("SONUÇ: Eşleşme bulundu! 2. satırdaki görev tamamlandı.");
            YeniGorevAta(2);
            gorevVarmis = true;
        }
        else
        {
            Debug.Log("SONUÇ: Yapılan eylem şu anki görev listesinde (tahtada) aktif değil! İşlem iptal.");
        }

        if (gorevVarmis)
        {
            if (playerEnergy != null)
            {
                playerEnergy.ParaKazan(3);
                Debug.Log("ÖDÜL: Görev başarıyla silindi ve 3 TL hesaba yattı!");
            }
            else
            {
                Debug.LogError("HATA: PlayerEnergy kodu bulunamadı! Para verilemiyor.");
            }
        }
        Debug.Log("-----------------------------");
    }
}