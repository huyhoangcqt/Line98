using UnityEngine;
using System.Collections.Generic;

//Viết base function for pooling floating text objects
public class FTPool : MonoBehaviour
{
    [SerializeField] private GameObject mRoot;

    private readonly Dictionary<int, Queue<GameObject>> pools = new Dictionary<int, Queue<GameObject>>();
    private readonly Dictionary<GameObject, int> prefabIds = new Dictionary<GameObject, int>();
    private readonly HashSet<GameObject> instances = new HashSet<GameObject>();

    public Transform Root
    {
        get
        {
            if (mRoot == null)
            {
                mRoot = new GameObject("FloatingTextPool").gameObject;
                mRoot.transform.SetParent(transform, false);
            }
            return mRoot.transform;
        }
    }

    public void Initialize(Transform root)
    {
        if (root != null)
        {
            mRoot = root.gameObject;
        }
    }

    public GameObject GetFromPool(GameObject prefab, Transform parent)
    {
        if (prefab == null)
        {
            Debug.LogError("[FloatingText] Cannot pool a null prefab.");
            return null;
        }

        int prefabId = prefab.GetInstanceID();
        Queue<GameObject> pool;
        if (!pools.TryGetValue(prefabId, out pool))
        {
            pool = new Queue<GameObject>();
            pools.Add(prefabId, pool);
        }

        GameObject instance = null;
        while (pool.Count > 0 && instance == null)
        {
            GameObject candidate = pool.Dequeue();
            if (candidate != null)
            {
                instance = candidate;
            }
        }

        if (instance == null)
        {
            instance = Instantiate(prefab);
            prefabIds[instance] = prefabId;
            instances.Add(instance);
        }

        instance.transform.SetParent(parent != null ? parent : Root, false);
        instance.SetActive(true);
        return instance;
    }

    public bool GiveBackToPool(GameObject instance)
    {
        if (instance == null)
        {
            return false;
        }

        int prefabId;
        if (!prefabIds.TryGetValue(instance, out prefabId))
        {
            if (instances.Remove(instance))
            {
                Destroy(instance);
                return true;
            }
            return false;
        }

        instance.SetActive(false);
        instance.transform.SetParent(Root, false);
        Queue<GameObject> pool;
        if (!pools.TryGetValue(prefabId, out pool))
        {
            pool = new Queue<GameObject>();
            pools.Add(prefabId, pool);
        }
        pool.Enqueue(instance);
        return true;
    }

    public void Clear()
    {
        foreach (GameObject instance in instances)
        {
            if (instance != null)
            {
                Destroy(instance);
            }
        }
        instances.Clear();
        prefabIds.Clear();
        pools.Clear();
    }
}