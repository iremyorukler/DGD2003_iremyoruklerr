using UnityEngine;

public class ZEksenindeDondurucu : MonoBehaviour
{
    [Header("Dönme Hızı")]
    public float hiz = 150f;

    void Update()
    {
        transform.Rotate(0,hiz * Time.deltaTime, 0 );
    }
}