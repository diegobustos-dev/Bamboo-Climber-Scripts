using HUD;
using UnityEngine;

namespace Background_Sprites
{
    public class IslandsScript : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private float parallaxFactor = 0.3f;
        [SerializeField] private float despawnDistance = 15f;
        [SerializeField] private Sprite[] randomSprites;
        [SerializeField] private float minScale = 0.05f;
        [SerializeField] private float maxScale = 0.28f;

        private SpriteRenderer _spriteRenderer;
        private CameraScrolling _cameraScript;
        private Transform _cameraTransform;

        void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (Camera.main != null)
            {
                _cameraTransform = Camera.main.transform;
                _cameraScript = Camera.main.GetComponentInParent<CameraScrolling>();
            }
        }

        void OnEnable()
        {
            if (randomSprites != null && randomSprites.Length > 0 && _spriteRenderer != null)
            {
                int randomIndex = Random.Range(0, randomSprites.Length);
                _spriteRenderer.sprite = randomSprites[randomIndex];
            }
            float randomSize = Random.Range(minScale, maxScale);
            transform.localScale = new Vector3(randomSize, randomSize, 1f);
        }

        void Update()
        {
            if (_cameraScript != null)
                transform.position += Vector3.up * (_cameraScript.CurrentSpeed * parallaxFactor * Time.deltaTime);

            if (_cameraTransform != null && transform.position.y < _cameraTransform.position.y - despawnDistance)
                gameObject.SetActive(false);
        }
    }
}
