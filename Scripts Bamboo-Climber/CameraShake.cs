using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;
    private Vector3 _originalLocalPos;
    private Coroutine _shakeCoroutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        _originalLocalPos = transform.localPosition; //posicion inicial guardada
    }

    public void TriggerShake(float duration, float magnitude)
    {
        if (_shakeCoroutine != null) StopCoroutine(_shakeCoroutine);
        _shakeCoroutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            Vector2 randomPoint = Random.insideUnitCircle * magnitude; //Cantidad de movimiento del shake
            transform.localPosition = _originalLocalPos + new Vector3(randomPoint.x, randomPoint.y, 0f); //Hacer el shake

            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = _originalLocalPos;
        _shakeCoroutine = null;
    }
}