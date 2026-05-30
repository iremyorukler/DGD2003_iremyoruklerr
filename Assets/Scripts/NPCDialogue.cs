using UnityEngine;
using TMPro;
using System.Collections;

public class NPCDialogue : MonoBehaviour
{
    [Header("NPC Information")]
    public string npcName = "Cunq";

    [TextArea(3, 5)]
    public string dialogueSentence = "I heard a weird splash from the bathroom earlier. Either the toilet is haunted, or you left something in there.";

    [Header("Audio Settings (Ses Ayarı)")]
    public AudioSource npcVoice; 

    [Header("Display Settings")]
    public float displayTime = 15f;

    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueTextUI;

    private Animator npcAnimator;
    private bool isPanelOpen = false;
    private Coroutine autoCloseCoroutine;

    void Start()
    {
        npcAnimator = GetComponent<Animator>();
        if (npcAnimator != null) npcAnimator.enabled = false;
    }

    public void Konus()
    {
        Talk();
    }

    public void Talk()
    {
        if (npcAnimator != null) npcAnimator.enabled = true;

        if (!isPanelOpen)
        {
            // Paneli ve yazıyı aç
            if (dialoguePanel != null) dialoguePanel.SetActive(true);
            if (dialogueTextUI != null) dialogueTextUI.text = npcName + ": " + dialogueSentence;
            if (npcVoice != null)
            {
                npcVoice.Play();
            }

            isPanelOpen = true;

            if (TaskSistemi.Instance != null) TaskSistemi.Instance.FizikselGorevYapildi(2);

            if (autoCloseCoroutine != null) StopCoroutine(autoCloseCoroutine);
            autoCloseCoroutine = StartCoroutine(AutoCloseTimer());
        }
        else
        {
            CloseDialogue();
        }
    }

    private IEnumerator AutoCloseTimer()
    {
        yield return new WaitForSeconds(displayTime);
        CloseDialogue();
    }

    private void CloseDialogue()
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        isPanelOpen = false;

        if (npcVoice != null && npcVoice.isPlaying)
        {
            npcVoice.Stop();
        }

        if (autoCloseCoroutine != null)
        {
            StopCoroutine(autoCloseCoroutine);
            autoCloseCoroutine = null;
        }
    }
}