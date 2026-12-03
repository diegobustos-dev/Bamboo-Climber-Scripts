using UnityEngine;

namespace HUD
{
    public class CameraScrolling : MonoBehaviour
    {
        //  public static CameraScrolling camera; //Instancia publica para condición de salir de la pantalla

        //atributos de movimiento de camara
        [Header("Configuration")]
        [SerializeField] private float startSpeed = 1f;
        [SerializeField] private float maxSpeed = 15f;
        [SerializeField] private float acceleration = 0.2f;

        private float _currentSpeed;
        private Vector3 _initialPosition;
    
        //Para usarlo en otras instancias de forma sencilla
        public float CurrentSpeed => _currentSpeed;
    
        void Start()
        {
            //camera = this; //Conectamos la camara a si misma
            _initialPosition = transform.position;
            _currentSpeed = 1f; //velocidad inicial
        }

        void Update()
        {
            //movimiento de camara por tiempo
            if (_currentSpeed < maxSpeed) _currentSpeed += acceleration * Time.deltaTime;
            transform.position += Vector3.up * _currentSpeed * Time.deltaTime;
        }

        public void Reset()
        {
            //reseteamos la camara a su posición inicial
            transform.position = _initialPosition;
            _currentSpeed = 1f;
        }
    }
}
