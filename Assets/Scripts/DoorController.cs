using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Door Settings")]
    public bool isOpen = false;
    public float openAngle = 90f;
    public float smoothSpeed = 2f;

    [Header("Audio Settings")]
    public AudioClip doorSound; 
    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        closedRotation = transform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
    }

    public void Interact()
    {
        isOpen = !isOpen; 
        if (doorSound != null)
        {
            AudioSource.PlayClipAtPoint(doorSound, transform.position);
        }

        Debug.Log("Door is " + (isOpen ? "Opening" : "Closing"));
    }

    void Update()
    {
        Quaternion target = isOpen ? openRotation : closedRotation;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, target, Time.deltaTime * smoothSpeed);
    }
}