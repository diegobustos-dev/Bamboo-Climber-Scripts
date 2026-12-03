using System.Collections.Generic;
using UnityEngine;

namespace Background_Sprites
{
    public class EnvironmentPoolManager : MonoBehaviour
    {
        public static EnvironmentPoolManager Instance;

        [System.Serializable]
        public class Pool
        {
            public string poolName;
            public GameObject prefab;
            public int size = 15;
        }

        [Header("Configuration")] 
        [SerializeField] private List<Pool> environmentPools;

        private Dictionary<string, Queue<GameObject>> _poolDictionary;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        void Start()
        {
            _poolDictionary = new Dictionary<string, Queue<GameObject>>();
            foreach (var pool in environmentPools)
            {
                Queue<GameObject> objectPool = new Queue<GameObject>();
                for (int i = 0; i < pool.size; i++)
                {
                    GameObject obj = Instantiate(pool.prefab, this.transform, true);
                    obj.SetActive(false);
                    objectPool.Enqueue(obj);
                }
                _poolDictionary.Add(pool.poolName, objectPool);
            }
        }

        public GameObject SpawnFromPool(string poolName, Vector3 position, Quaternion rotation)
        {
            if (!_poolDictionary.ContainsKey(poolName)) return null;
            GameObject objToSpawn = _poolDictionary[poolName].Dequeue();
            objToSpawn.SetActive(true);
            objToSpawn.transform.position = position;
            objToSpawn.transform.rotation = rotation;
        
            _poolDictionary[poolName].Enqueue(objToSpawn);
        
            return objToSpawn;
        }
    }
}
