using UnityEngine;
using UnityEngine.AddressableAssets;

public class AddressableTest : MonoBehaviour
{
    void Start()
    {
        Addressables.InstantiateAsync("TestObjesi");
        Debug.Log("Addressables ile obje başarıyla sahneye çağrıldı!");
    }
}