using UnityEngine;

namespace Enemies_Player
{
    public class AttackPlayer : MonoBehaviour
    {
        [Header("Configuration")] 
        [SerializeField] private int damage = 1;
        [SerializeField] private float lifeTime = 0.2f;

    
        void Start()
        {
            Destroy(gameObject, lifeTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                print("ENEMIGO GOLPEADO");
                other.GetComponent<BasicEnemy>().OnHit(damage);
            }
        }
    }
}
