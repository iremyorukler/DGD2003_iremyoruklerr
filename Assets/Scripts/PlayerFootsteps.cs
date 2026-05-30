using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [Header("Audio Settings (Ses Ayarları)")]
    public AudioSource footstepAudioSource;

    [Tooltip("Sadece yürürken çalacak ses dosyası")]
    public AudioClip walkSound;

    [Tooltip("Shift'e basıp koşarken çalacak ses dosyası")]
    public AudioClip runSound;

    void Update()
    {
        bool isMoving = Input.GetAxis("Horizontal") != 0 || Input.GetAxis("Vertical") != 0;

        bool isRunning = Input.GetKey(KeyCode.LeftShift);

        if (isMoving)
        {
            AudioClip correctSound = isRunning ? runSound : walkSound;
            if (footstepAudioSource.clip != correctSound || !footstepAudioSource.isPlaying)
            {
                footstepAudioSource.clip = correctSound;
                footstepAudioSource.Play();
            }
        }
        else
        {
            if (footstepAudioSource.isPlaying)
            {
                footstepAudioSource.Stop();
            }
        }
    }
}