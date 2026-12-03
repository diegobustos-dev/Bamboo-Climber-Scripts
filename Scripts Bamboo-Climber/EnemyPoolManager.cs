using System;
using System.Collections.Generic;
using UnityEngine;

namespace Enemies_Player
{
    public class EnemyPoolManager : MonoBehaviour
    {
        public static EnemyPoolManager Instance;

        [Serializable]
        public class Pool
        {
            public string enemyName;
            public GameObject prefab;
            public int size = 30;
        }
    
        [Header("Configuration enemies")]
        [SerializeField] private List<Pool> enemyPools;
    
        private Dictionary<string, Queue<GameObject>> _poolDictionary;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        void Start() //Creamos la pool dependiendo de cuantos enemigos queramos (size), se meten en la lista y se ocultan
        {
            _poolDictionary = new Dictionary<string, Queue<GameObject>>();
            foreach (var pool in enemyPools)
            {
                Queue<GameObject> objectPool = new Queue<GameObject>();
                for (int i = 0; i < pool.size; i++)
                {
                    GameObject obj = Instantiate(pool.prefab, this.transform, true);
                    obj.SetActive(false);
                    AssignPoolName(obj, pool.enemyName);
                    objectPool.Enqueue(obj);
                }
                _poolDictionary.Add(pool.enemyName, objectPool);
            }
        }

        private void AssignPoolName(GameObject obj, string poolName)
        {
            if (obj.TryGetComponent(out BasicEnemy basicEnemy))
                basicEnemy.enemyName = poolName;
            else if (obj.TryGetComponent(out EnemyProjectile projectile))
                projectile.enemyName = poolName;
        }
        
        //Spawneamos a los enemigos de la queue, quitamos al primero q sea false, para luego meterlo en la fila al final para volver a reutilizarlo
        public GameObject SpawnFromPool(string enemyName, Vector3 position, Quaternion rotation) 
        {
            if (!_poolDictionary.ContainsKey(enemyName)) return null;

            GameObject enemyToSpawn = null;

            if (_poolDictionary[enemyName].Count > 0)
                enemyToSpawn = _poolDictionary[enemyName].Dequeue();

            enemyToSpawn.transform.SetParent(transform);
            enemyToSpawn.transform.position = position;
            enemyToSpawn.transform.rotation = rotation;
            enemyToSpawn.SetActive(true);
        
            return enemyToSpawn;
        }

        public void ReturnToPool(string enemyName, GameObject enemyObj)
        {
            if (string.IsNullOrEmpty(enemyName) || !_poolDictionary.ContainsKey(enemyName))
            {
                enemyObj.SetActive(false);
                return;
            }

            enemyObj.transform.SetParent(transform);
            enemyObj.SetActive(false);
            _poolDictionary[enemyName].Enqueue(enemyObj);
        }
    }
}
