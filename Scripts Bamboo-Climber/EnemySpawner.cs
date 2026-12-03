using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Enemies_Player
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Spawn Configuration")]
        [SerializeField] private string frontShieldName = "FrontShield";
        [SerializeField] private string sideShieldName = "LateralShield";
        [SerializeField] private string ninjaName = "GrabbedEnemy";
        
        [SerializeField] private float minTimeBetweenSpawns = 2f;
        [SerializeField] private float maxTimeBetweenSpawns = 4.5f;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private float phase2Time = 10f;
        [SerializeField] private float phase3Time = 20f;
        
        private bool _isSpawning = true;
        private float _elapsedTime = 0f;
        
        void Start()
        {
            StartCoroutine(SpawnRoutine());
        }
        
        void Update()
        {
            if (_isSpawning) _elapsedTime += Time.deltaTime;
            if (_elapsedTime >= 60)
            {
                minTimeBetweenSpawns = 1.5f;
                maxTimeBetweenSpawns = 2.5f;
            }

            if (_elapsedTime >= 120)
            {
                minTimeBetweenSpawns = 1f;
                maxTimeBetweenSpawns = 1.5f;
            }
        }
        
        private IEnumerator SpawnRoutine()
        {
            while (_isSpawning)
            {
                float randomWait = Random.Range(minTimeBetweenSpawns, maxTimeBetweenSpawns);
                yield return new WaitForSeconds(randomWait); 
                
                SpawnEnemy();
            }
        }

        private void SpawnEnemy()
        {
            if (spawnPoints.Length <= 0) return;
        
            int randomIndex = Random.Range(0, spawnPoints.Length);
            Transform selectedSpawnPoint = spawnPoints[randomIndex];

            string selectedEnemy = DetermineEnemyType();
        
            EnemyPoolManager.Instance.SpawnFromPool(selectedEnemy, selectedSpawnPoint.position, Quaternion.identity);
        }

        private string DetermineEnemyType()
        {
            if (_elapsedTime < phase2Time)
            {
                return frontShieldName;
            }
            else if (_elapsedTime < phase3Time)
            {
                int randomChoice = Random.Range(0, 2);
                return (randomChoice == 0) ? frontShieldName : sideShieldName;
            }
            else
            {
                int randomChoice = Random.Range(0, 3);
                
                if (randomChoice == 0) return frontShieldName;
                if (randomChoice == 1) return sideShieldName;
                return ninjaName;
            }
        }
        public void StopSpawning()
        {
            _isSpawning = false;
        }

    }
}
