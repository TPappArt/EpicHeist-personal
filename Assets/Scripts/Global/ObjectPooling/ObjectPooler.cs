using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    public static ObjectPooler Instance;
    public enum TagType { MoneyPopupIcon };

    [System.Serializable]
    public class Pool
    {
        public TagType Tag;
        public GameObject Prefab;
        public Transform Parent;
        public int Size;
    }

    [SerializeField] private List<Pool> pools = new List<Pool>();
    [SerializeField] private Dictionary<TagType, Queue<GameObject>> poolDictionary = new Dictionary<TagType, Queue<GameObject>>();

    private GameObject objectToSpawn;

    private void Awake()
    {
        Instance = this;

        ////Try remove
        //poolDictionary = new Dictionary<TagType, Queue<GameObject>>();

        foreach(Pool pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            for(int i = 0; i < pool.Size; ++i)
            {
                GameObject obj = Instantiate(pool.Prefab);
                obj.SetActive(false);

                if(pool.Parent != null)
                {
                    obj.transform.SetParent(pool.Parent);
                }

                objectPool.Enqueue(obj);
            }

            poolDictionary.Add(pool.Tag, objectPool);
        }
    }

    public GameObject SpawnFromPool(TagType tag, Vector3 pos, Quaternion rot)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogError("OBJECT POOLER : The requested tag does not exist !");
            return null;
        }

        objectToSpawn = poolDictionary[tag].Dequeue();

        objectToSpawn.SetActive(true);
        objectToSpawn.transform.position = pos;
        objectToSpawn.transform.rotation = rot;

        IPooledObject pooledObj = objectToSpawn.GetComponent<IPooledObject>();
        pooledObj?.OnObjectSpawn();

        poolDictionary[tag].Enqueue(objectToSpawn);

        return objectToSpawn;
    }
}
