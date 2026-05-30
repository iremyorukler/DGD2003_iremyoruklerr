using UnityEngine;
using TMPro;
using System.Collections;

public class TaskSistemi : MonoBehaviour
{
    public static TaskSistemi Instance;

    [Header("UI Panels")]
    public GameObject taskPaneli;

    [Header("Task Texts")]
    public TextMeshProUGUI taskText1;
    public TextMeshProUGUI taskText2;

    [Header("Audio Settings")]
    public AudioClip taskCompleteSound;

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

        if (aktifGorev1 == yapilanGorevID)
        {
            aktifGorev1 = -1; 
            StartCoroutine(GorevTamamlamaEfekti(1, yapilanGorevID));
        }

        if (aktifGorev2 == yapilanGorevID)
        {
            aktifGorev2 = -1; 
            StartCoroutine(GorevTamamlamaEfekti(2, yapilanGorevID));
        }
    }

    private IEnumerator GorevTamamlamaEfekti(int kacinciSira, int bitenGorevID)
    {
        if (playerEnergy != null)
        {
            playerEnergy.ParaKazan(3);
        }

        if (taskCompleteSound != null)
        {
            AudioSource.PlayClipAtPoint(taskCompleteSound, transform.position);
        }

        string bitenGorevIsmi = gorevListesi[bitenGorevID];

        if (kacinciSira == 1 && taskText1 != null)
        {
            taskText1.text = "<s>" + bitenGorevIsmi + "</s> <color=green>DONE!</color>";
        }
        else if (kacinciSira == 2 && taskText2 != null)
        {
            taskText2.text = "<s>" + bitenGorevIsmi + "</s> <color=green>DONE!</color>";
        }

        yield return new WaitForSecondsRealtime(1.5f);
        YeniGorevAta(kacinciSira);
    }
}