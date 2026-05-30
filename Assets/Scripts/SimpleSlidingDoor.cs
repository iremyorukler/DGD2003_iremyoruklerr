using UnityEngine;

public class SimpleSlidingDoor : MonoBehaviour
{
    [Header("Door Panels (Kapı Parçaları)")]
    public Transform leftDoorPanel; 
    public Transform rightDoorPanel; 

    [Header("Door Settings (Ayarlar)")]
    public float slideDistance = 1.5f;
    public float slideSpeed = 5f;

    [Tooltip("İndirilen modelin yönüne göre kapılar ters yöne kayarsa bunu işaretle")]
    public bool moveOnZAxis = false;

    private Vector3 leftClosedPos;
    private Vector3 rightClosedPos;
    private bool isOpen = false;

    void Start()
    {
        if (leftDoorPanel != null) leftClosedPos = leftDoorPanel.localPosition;
        if (rightDoorPanel != null) rightClosedPos = rightDoorPanel.localPosition;
    }

    void Update()
    {
        if (leftDoorPanel == null || rightDoorPanel == null) return;

        Vector3 leftTarget = leftClosedPos;
        Vector3 rightTarget = rightClosedPos;

        if (isOpen)
        {
            Vector3 slideVector = moveOnZAxis ? new Vector3(0, 0, slideDistance) : new Vector3(slideDistance, 0, 0);

            leftTarget = leftClosedPos - slideVector; 
            rightTarget = rightClosedPos + slideVector;
        }
        leftDoorPanel.localPosition = Vector3.Lerp(leftDoorPanel.localPosition, leftTarget, Time.deltaTime * slideSpeed);
        rightDoorPanel.localPosition = Vector3.Lerp(rightDoorPanel.localPosition, rightTarget, Time.deltaTime * slideSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isOpen = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isOpen = false;
        }
    }
}