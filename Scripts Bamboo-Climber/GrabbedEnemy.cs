using UnityEngine;

namespace Enemies_Player
{
    public class GrabbedEnemy : MonoBehaviour
    {
        [Header("Movement & Position")]
        [SerializeField] private float fallSpeed = 5f;
        [SerializeField] private float targetCameraYOffset = 5f;
    
        [Header("Shooting System")]
        [SerializeField] private string projectilePoolName = "EnemyProjectile";
        [SerializeField] private Transform shootPoint;
        [SerializeField] private float shootInterval = 2f;
    
        private Transform _cameraTransform;
        private bool _isGrabbed = false;
        private float _shootTimer;
    
        void Awake()
        {
            if (Camera.main != null) _cameraTransform = Camera.main.transform;
        }

        void OnEnable() //Siempre q viene desde la Pool (se ejecuta al ser creada)
        {
            _isGrabbed = false;
            _shootTimer = shootInterval;
        }

        void Update()
        {
            if (!_isGrabbed && _cameraTransform != null)
            {
                transform.position += Vector3.down * (fallSpeed * Time.deltaTime);
                if (transform.position.y <= _cameraTransform.position.y + targetCameraYOffset)
                {
                    _isGrabbed = true;
                    transform.position = new Vector3(transform.position.x, _cameraTransform.position.y + targetCameraYOffset, transform.position.z);
                    transform.SetParent(_cameraTransform);
                }
            }
            else if (_isGrabbed)
            {
                _shootTimer -= Time.deltaTime;
                if (_shootTimer <= 0)
                {
                    Shoot();
                    _shootTimer = shootInterval;
                }
            }
        }

        public void Shoot()
        {
            if (shootPoint != null)
            {
                SoundManager.Instance.PlayShurikenThrow();
                EnemyPoolManager.Instance.SpawnFromPool(projectilePoolName, shootPoint.position, Quaternion.identity);
                print("PIU PIU SE DISPARA");
            }
        }
    }
}
