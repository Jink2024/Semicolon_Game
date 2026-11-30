using UnityEngine;
using UnityEngine.Pool;

public class SemicolonManager : MonoBehaviour
{
    public static SemicolonManager Instance { get; private set; }

    [SerializeField] private GameObject semicolonPrefab;
    private ObjectPool<GameObject> pool;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        pool = new ObjectPool<GameObject>(
            createFunc: () => Instantiate(semicolonPrefab),
            actionOnGet: (obj) => obj.SetActive(true),
            actionOnRelease: (obj) => obj.SetActive(false),
            actionOnDestroy: (obj) => Destroy(obj),
            collectionCheck: false,
            defaultCapacity: 1,
            maxSize: 1
        );
    }

    public GameObject Spawn(Vector3 position, Quaternion rotation)
    {
        GameObject obj = pool.Get();
        obj.transform.SetPositionAndRotation(position, rotation);
        return obj;
    }

    public void ReturnToPool(GameObject obj)
    {
        pool.Release(obj);
    }
}
