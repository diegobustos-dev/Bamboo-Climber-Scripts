using System;
using HUD;
using TMPro.EditorUtilities;
using UnityEngine;
using UnityEngine.Serialization;

namespace Enemies_Player
{
    public class BasicEnemy : MonoBehaviour
    {
        public enum ShieldType {None, Front, Lateral}
        //atributos del enemigo basico
        [Header("Configuration")]
        [FormerlySerializedAs("health")] [SerializeField] private int maxHealth = 1;
        [FormerlySerializedAs("_shieldType")] [SerializeField] private ShieldType shieldType = ShieldType.None;
        [SerializeField] [Range(0, 15)] private float despawnDistance = 10f;
    
        [Header("Score")]
        [SerializeField] [Range(0, 100)] private int scoreValue = 50;
        
        public string enemyName { get; set; }
        
        private int _currentHealth;
        private Rigidbody2D _rb;
        private Transform _player;
        private Transform _mainCamera;

        private EnemyProjectile _enemyProjectile;

        //prefabs de daño
        private static GameObject _shieldImpactFXPrefab;
        private static GameObject _slashFXPrefab;

        void Awake()
        {
            //obtenemos rigidbody
            _rb = GetComponent<Rigidbody2D>();
            _rb.freezeRotation = true; 
            _rb.gravityScale = 0f;
            //obtenemos la camara
            if(Camera.main != null) _mainCamera = Camera.main.transform;

            //cargamos el prefab del efecto del impacto
            if (_shieldImpactFXPrefab == null)
            {
                _shieldImpactFXPrefab = Resources.Load<GameObject>("FX/ShieldImpactFX");
            }   

            //cargamos prefab de daño
            if (_slashFXPrefab == null)
            {
                _slashFXPrefab = Resources.Load<GameObject>("FX/SlashFX");
            }
            
        }
        private void OnEnable()
        {
            _currentHealth = maxHealth;
            if (_player == null)
            {
                GameObject playerObj = GameObject.FindWithTag("Player");
                if (playerObj != null) _player = playerObj.transform;
            }
        }

        private void FixedUpdate()
        {
            if (_mainCamera != null)
                if (transform.position.y < _mainCamera.position.y - despawnDistance)
                    Die();
        }

        //Funcion efecto de partículas al impactar con el escudo
        private void PlayShieldImpact(Vector2 position, Quaternion rotation)
        {
            if (_shieldImpactFXPrefab != null)
            {
                GameObject impactEffect = Instantiate(_shieldImpactFXPrefab, position, rotation);
                Destroy(impactEffect, 1f);
            }
        }

        //función efecto de partíclas al dañar a un enemigo
        private void PlaySlashFX(Vector2 position, Quaternion rotation)
        {
            if(_slashFXPrefab != null)
            {
                GameObject slashEffect = Instantiate(_slashFXPrefab, position, rotation);
                Destroy(slashEffect, 1f);
            }
        }

        //calculamos la posición entre el enemigo y el jugador
        private Vector2 CalculatePosition()
        {
            Vector2 impactPosition = Vector2.LerpUnclamped((Vector2)transform.position, (Vector2)_player.position, -0.2f);
            return impactPosition;

        }


        //funcion de daño al enemigo
        public void OnHit(int damage)
        {
            if (!_player) return;
        
            bool isFrontAttack = MathF.Abs(transform.position.x - _player.position.x) < 1.5f;
            bool isleftSideAttack = _player.position.x < transform.position.x;
            if (shieldType == ShieldType.Front && isFrontAttack)
            {

                RandomImpactSound(); // Reproducir un sonido de impacto aleatorio del escudo frontal
                print("BLOQUEADO POR EL ESCUDO FRONTAL");

                //calculamos el angulo y posicion del impacto
                Vector2 impactPosition = (Vector2)transform.position + new Vector2(0, -1.5f);
                Quaternion impactRotation = Quaternion.Euler(0f, 0f, 180f); 
                PlayShieldImpact(impactPosition, impactRotation); // Reproducir el efecto de partículas del impacto

                if (CameraShake.Instance != null)  CameraShake.Instance.TriggerShake(0.2f, 0.15f);
                
                return;
            }

            if (shieldType == ShieldType.Lateral && !isFrontAttack)
            {
                RandomImpactSound();
                print("BLOQUEADO POR LOS ESCUDOS LATERALES");

                //calculamos el angulo y posicion del impacto
                float xoffset;
                if (isleftSideAttack) xoffset = -1f; //si el ataque viene desde la izquierda, offset es negativo
                else xoffset = 1f; //si viene por derecha, positivo

                Vector2 impactPosition = (Vector2)transform.position + new Vector2(xoffset, 0);

                float rotation;
                if (isleftSideAttack) rotation = 90f; else rotation = -90f; 

                Quaternion impactRotation = Quaternion.Euler(0f, 0f, rotation); 
                PlayShieldImpact(impactPosition, impactRotation); // Reproducir el efecto de partículas del impacto



                if (CameraShake.Instance != null)  CameraShake.Instance.TriggerShake(0.2f, 0.15f);
                
                return;
            }

            
        
            _currentHealth -= damage;

            Vector2 slashPositon = CalculatePosition();
            float rot = isFrontAttack ? 180f : isleftSideAttack ? 90f : -90f; //calculamos los grados dependiendo de la rotación
            Quaternion slashRotation = Quaternion.Euler(0f, 0f, rot);

            PlaySlashFX(slashPositon, slashRotation); //reproducimos el efecto solo si hubo daño;

            
            if (_currentHealth <= 0)
            {
                if(ScoreSystem.Instance != null) ScoreSystem.Instance.AddScore(scoreValue);
                SoundManager.Instance.PlayHit(); // Reproducir el sonido de golpe solo al morir por el jugador
                Die();
            }
        }

        void RandomImpactSound()
        {
            int randomImpact = UnityEngine.Random.Range(0, 2); // Genera un número aleatorio entre 0 y 1
            switch (randomImpact)
            {
                case 0:
                    SoundManager.Instance.PlayShieldImpact1(); 
                    break;
                case 1:
                    SoundManager.Instance.PlayShieldImpact2(); 
                    break;
            }
        }

        //funcion de muerte
        public void Die()
        {
            //agregar posibles sonidos, animaciones, efectos, etc.
            if (EnemyPoolManager.Instance)
                EnemyPoolManager.Instance.ReturnToPool(enemyName, gameObject);
            else
            {
                transform.SetParent(null);
                gameObject.SetActive(false);
            }
        }
    }
}
