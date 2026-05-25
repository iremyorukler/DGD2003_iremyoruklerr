using UnityEngine;

public class NPCDiyalog : MonoBehaviour
{
    [Header("NPC Bilgileri")]
    public string npcIsmi = "Öğrenci";
    [TextArea]
    public string soyleyecegiCumle = "Merhaba! Sonunda benimle konuştun.";
    private Animator npcAnimatoru;

    void Start()
    {
        npcAnimatoru = GetComponent<Animator>();
        if (npcAnimatoru != null)
        {
            npcAnimatoru.enabled = false;
        }
    }

    public void Konus()
    {
        Debug.Log(npcIsmi + ": " + soyleyecegiCumle);

        if (npcAnimatoru != null)
        {
            npcAnimatoru.enabled = true;
        }
    }
}