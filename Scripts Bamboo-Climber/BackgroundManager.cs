using HUD;
using UnityEngine;

namespace Background_Sprites
{
    public class BackgroundManager : MonoBehaviour
    {
        [Header("Sky")]
        [SerializeField] private Transform skyTransform;
        [SerializeField] private float skyParallax = 0.5f;
        [SerializeField] private float skyDistanceToDespawn = 20f;
        [SerializeField] private float skyTeleportOffset = 40f;

        [Header("Island Spawn")]
        [SerializeField] private string islandPoolName = "Island";
        [SerializeField] private float minSpawnInterval = 2f;
        [SerializeField] private float maxSpawnInterval = 6f;
        [SerializeField] private float spawnWidth = 5f; 
        [SerializeField] private float spawnHeightOffset = 15f; 

        private float _islandTimer;
        private CameraScrolling _cameraScript;
        private Transform _cameraTransform;

        void Start()
        {
            _islandTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
        
            if (Camera.main != null) 
            {
                _cameraTransform = Camera.main.transform;
                _cameraScript = Camera.main.GetComponentInParent<CameraScrolling>();
            }
        }

        void Update()
        {
            if (_cameraScript == null || _cameraTransform == null) return;

            if (skyTransform != null)
            {
                skyTransform.position += Vector3.up * (_cameraScript.CurrentSpeed * skyParallax * Time.deltaTime);
                if (skyTransform.position.y < _cameraTransform.position.y - skyDistanceToDespawn)
                {
                    Vector3 newPos = skyTransform.position;
                    newPos.y += skyTeleportOffset;
                    skyTransform.position = newPos;
                }
            }

            _islandTimer -= Time.deltaTime;
            if (_islandTimer <= 0f)
            {
                SpawnIsland();
                _islandTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
            }
        }

        private void SpawnIsland()
        {
            float randomX = Random.Range(-spawnWidth, spawnWidth);
            Vector3 spawnPosition = new Vector3(_cameraTransform.position.x + randomX, _cameraTransform.position.y + spawnHeightOffset, 5f);
        
            EnvironmentPoolManager.Instance.SpawnFromPool(islandPoolName, spawnPosition, Quaternion.identity);
        }
    }
}
