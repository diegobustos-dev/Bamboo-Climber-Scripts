using System.Collections;
using HUD;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Enemies_Player
{
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController playerInstance; //se agrego instancia para el hud
        public SoundManager soundManager; //llamamos la referencia de soundManager a

        [Header("Configuration")]
        [SerializeField] private float verticalSpeed = 5f; 
        [SerializeField] [Range(0f, 20f)] private float lateralSpeed = 15f; 
        //[SerializeField] private float lateralDistance = 2.5f; 
        [SerializeField] private LayerMask laneLayer;
        [SerializeField] private float searchDistance = 5f; 
        [SerializeField] public int live = 3; //se cambio a public para el hud (cambio momentaneo hasta tener gamemanager)
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Header("Controls")]
        [SerializeField] private InputActionReference movement;
    
        [Header("Attack System")]
        [SerializeField] private float attackCooldown = 0.3f;
        [SerializeField] private InputActionReference attackLeft;
        [SerializeField] private InputActionReference attackRight;
        [SerializeField] private InputActionReference attackFront;
        
        [SerializeField] private GameObject leftSwingPrefab;
        [SerializeField] private GameObject rightSwingPrefab;
        [SerializeField] private GameObject frontThrustPrefab;
    
        [SerializeField] private Vector2 leftOffset = new Vector2(-1f, 0f);
        [SerializeField] private Vector2 frontOffset = new Vector2(0f, 1f);
        [SerializeField] private Vector2 rightOffset = new Vector2(1f, 0f);

        //lugar donde se instancian los efectos de particula
        [Header("Particle Systems")]
        [SerializeField] private ParticleSystem dust;
        [SerializeField] private ParticleSystem leaves;

        private Rigidbody2D _rb;
        private Vector2 _movement;
        private Camera _mainCamera;
    
        private float _positionX;
        private bool _isChangingLane = false;
        private bool _horizontalPressed = false;
    
        private float _lastAttackTime = -10f;
        //private bool _isFacingRight = true;
        private float _vulnerabilityDuration = 1f;
        private bool _isVulnerable = true;

        private CameraScrolling _cameraScrolling;

        void Start()
        {
            playerInstance = this;
            if (Camera.main != null)  _cameraScrolling = Camera.main.GetComponentInParent<CameraScrolling>();

            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            spriteRenderer = GetComponent<SpriteRenderer>();
            _mainCamera = Camera.main;
            _positionX = transform.position.x;
        }

        private void OnEnable()
        {
            movement.action.Enable();
            attackLeft.action.Enable();
            attackRight.action.Enable();
            attackFront.action.Enable();

            movement.action.performed += OnMove;
            movement.action.canceled += OnMove;

            attackLeft.action.started += OnAttackLeft;
            attackRight.action.started += OnAttackRight;
            attackFront.action.started += OnAttackFront;
        }

        private void OnDisable()
        {
            movement.action.Disable();
            attackLeft.action.Disable();
            attackRight.action.Disable();
            attackFront.action.Disable();
        
            movement.action.performed -= OnMove;
            movement.action.canceled -= OnMove;

            attackLeft.action.started -= OnAttackLeft;
            attackRight.action.started -= OnAttackRight;
            attackFront.action.started -= OnAttackFront;
        }

        private void OnMove(InputAction.CallbackContext obj)
        {
            _movement = obj.ReadValue<Vector2>();
        }

        private void OnAttackLeft(InputAction.CallbackContext obj)
        {
            if (CanAttack())
            {
                _lastAttackTime = Time.time;
                GameObject hitbox = Instantiate(leftSwingPrefab, transform);
                hitbox.transform.localPosition = leftOffset;
                soundManager.PlaySideSwing(); //reproducimos el efecto de sonido

                print("ATAQUE IZQUIERDA");
            }
        }    
        private void OnAttackRight(InputAction.CallbackContext obj)
        {
            if (CanAttack())
            {
                _lastAttackTime = Time.time;
                GameObject hitbox = Instantiate(rightSwingPrefab, transform);
                hitbox.transform.localPosition = rightOffset;
                soundManager.PlaySideSwing(); //reproducimos el efecto de sonido

                print("ATAQUE DERECHA");
            }
        }    
        private void OnAttackFront(InputAction.CallbackContext obj)
        {
            if (CanAttack())
            {
                _lastAttackTime = Time.time;
                GameObject hitbox = Instantiate(frontThrustPrefab, transform);
                hitbox.transform.localPosition = frontOffset;
                soundManager.PlayStockade(); //reproducimos el efecto de sonido

                print("ATAQUE FRENTE");
            }
        }

        private void ChangeLane(int direction)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(transform.position, Vector2.right * direction, searchDistance, laneLayer);
            foreach (RaycastHit2D hit in hits)
            {
                if (Mathf.Abs(hit.transform.position.x - transform.position.x) > 0.5f)
                {
                    _positionX = hit.transform.position.x;
                    _isChangingLane = true;
                    
                    //reproducimos efecto de hojas dependiendo de la direccion y rotacion con un instantiate
                    float rotation;
                    if (direction > 0) rotation = -45f;
                    else rotation = 180f;

                    Quaternion leaveRotation = Quaternion.Euler(0f, 0f, rotation);

                    ParticleSystem leaveInstance = Instantiate(leaves, new Vector3(transform.position.x, transform.position.y - 0.3f, transform.position.z) , leaveRotation);

                    //añadimos la velocidad del jugador para simular impulso
                    Rigidbody2D leaveMotion = leaveInstance.GetComponent<Rigidbody2D>();
                    leaveMotion.linearVelocity = new Vector2(direction * 10, _rb.linearVelocityY);

                    leaveInstance.Play();

                    //desruimos despues de 3 segundos
                    Destroy(leaveInstance.gameObject, 2f);

                    soundManager.PlayJump(); //reproducimos el efecto de sonido

                    return;
                }
            }

        
            /* PARA GIRAR LA SPRITE
        if(direction > 0 && !_isFacingRight) TurnOver():
        if(direction < 0 && _isFacingRight) TurnOver():
        */
        }

        /* PARA GIRAR LA SPRITE EN CASO DE NECESITARLO
     private void TurnOver()
    {
        _isFacingRight = !_isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1f;
        transform.localScale = localScale;
    }
    */
    
        private bool CanAttack()
        {
            return Time.time >= _lastAttackTime + attackCooldown;
        }

        void Update()
        {
            if (Mathf.Abs(_movement.x) > 0.1f)
            {
                if (!_horizontalPressed && !_isChangingLane)
                {
                    _horizontalPressed = true;
                    int direction = _movement.x > 0 ? 1 : -1;
                    ChangeLane(direction);
                }
            }
            else _horizontalPressed = false;
        }

        private void FixedUpdate()
        {
            float cleanY = 0f;
            if (_movement.y > 0.1f) cleanY = 1f;
            else if (_movement.y < -0.1f) cleanY = -1f;
        
            float velY = cleanY * verticalSpeed;
            float velX = 0f;

            //calcular el ancho y alto de la cámara para los límites
            float cameraY = _mainCamera.transform.position.y;
            float cameraUpsideLimit = cameraY + _mainCamera.orthographicSize;
            float cameraDownsideLimit = cameraY - _mainCamera.orthographicSize;

            //no creo que haya necesidad de agregar los limites en x, ya que el jugador se mueve en carriles :p

            //condiciónes de límites de la cámara
            if (_rb.position.y > cameraUpsideLimit)
            {
                TakeDamage();
                print("Fuera de los límites superiores");
                _rb.position = new Vector2(_rb.position.x, cameraY);
            }
            else if (_rb.position.y < cameraDownsideLimit)
            {
                TakeDamage();
                print("Fuera de los límites inferiores");
                _rb.position = new Vector2(_rb.position.x, cameraY);
            }


            if (_isChangingLane)
            {
                float distance = _positionX - _rb.position.x;
                float step = lateralSpeed * Time.fixedDeltaTime;
                if (Mathf.Abs(distance) <= step)
                {
                    _rb.position = new Vector2(_positionX, _rb.position.y);
                    _isChangingLane = false;
                    velX = 0f;

                    //reproducimos el efecto de polvo
                    dust.Stop();
                    dust.Play();
                }
                else
                {
                    velX = Mathf.Sign(distance) * lateralSpeed;
                    velY = 0f;
                }
            }
            _rb.linearVelocity = new Vector2(velX, velY + _cameraScrolling.CurrentSpeed/2f);
        }

        private void TakeDamage()
        {
            if (_isVulnerable)
            {
                live--;
                soundManager.PlayLosedLife(); //reproducimos el efecto de sonido
                if (CameraShake.Instance != null)  CameraShake.Instance.TriggerShake(0.4f, 0.3f);
                if (live <= 0)
                {
                    print("HAS MUERTO W");
                    if (ScoreSystem.Instance) ScoreSystem.Instance.SaveScoreToSession();
                    GameOver();
                }
                else
                {
                    //Iniciamos la interfaz IEnumerator para activar la vulnerabilidad
                    StartCoroutine(VulnerabilityTime());
                }
            }
        }


        private IEnumerator VulnerabilityTime() //funcion de invulnerabilidad
        {
            _isVulnerable = false;
            float _frameVulnerability = 0f;

            //bucle while mientras exista el tiempo de vulnerabilidad
            while (_frameVulnerability < _vulnerabilityDuration)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled; //alternar visibilidad del sprite mientras haya una vulnerabilidad
                yield return new WaitForSeconds(0.1f); //yield comunica un pausado temporal de la ejecución, para así hacer parpadear cada 0.1 segundos

                _frameVulnerability += 0.1f;
            }

            if (spriteRenderer != null) //asegurr que esté visible después de la vulnerabilidad
            {
                spriteRenderer.enabled = true;
            }
            _isVulnerable = true;
        }
    
        //funcion de colision con enemigos
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Projectile"))
            {
                TakeDamage();
                if (collision.TryGetComponent(out BasicEnemy enemy))
                    enemy.Die();
                else if (collision.TryGetComponent(out EnemyProjectile projectile))
                    projectile.ReturnToPool();
                print("COLISION_ENEMIGO");
            }
        }

        private void GameOver()
        {
            if(live < 1) SceneManager.LoadScene("GameOverMenu");
        }
    }
}
