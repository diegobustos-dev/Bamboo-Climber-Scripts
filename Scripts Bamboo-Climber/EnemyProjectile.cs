using UnityEngine;

namespace Enemies_Player
{
    public class EnemyProjectile : MonoBehaviour
    {
        [SerializeField] private float speed = 8f;
        [SerializeField] private float lifeTime = 4f;

        public string enemyName { get; set; }
        private float _timer;
    
        void OnEnable()
        {
            _timer = lifeTime;    
        }

        void Update()
        {
            transform.position += Vector3.down * (speed * Time.deltaTime);
            _timer -= Time.deltaTime;
            if(_timer <= 0f) gameObject.SetActive(false);
        }

        private void OnBecameInvisible()
        {
            if (gameObject.activeInHierarchy) 
                ReturnToPool();
        }
        public void ReturnToPool()
        {
            if (EnemyPoolManager.Instance != null)
                EnemyPoolManager.Instance.ReturnToPool(enemyName, gameObject);
            else
                gameObject.SetActive(false);
        }
    }
}
