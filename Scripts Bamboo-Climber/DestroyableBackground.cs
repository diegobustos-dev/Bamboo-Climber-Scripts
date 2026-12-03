using HUD;
using UnityEngine;

namespace Background_Sprites
{
    public class DestroyableBackground : MonoBehaviour
    {
        [SerializeField] private float parallaxFactor = 0.5f;
        [SerializeField] private float destroyDistance = 20f;

        private CameraScrolling _cameraScript;
        private Transform _cameraTransform;

        void Awake()
        {
            if (Camera.main != null)
            {
                _cameraTransform = Camera.main.transform;
                _cameraScript = Camera.main.GetComponentInParent<CameraScrolling>();
            }
        }

        void Update()
        {
            if (_cameraScript != null)
                transform.position += Vector3.up * (_cameraScript.CurrentSpeed * parallaxFactor * Time.deltaTime);

            if (_cameraTransform != null && transform.position.y < _cameraTransform.position.y - destroyDistance)
                Destroy(gameObject);
        }
    }
}
