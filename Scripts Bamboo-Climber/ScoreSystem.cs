using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace HUD
{
    public class ScoreSystem : MonoBehaviour
    {
        [Header("Sprites")] 
        [SerializeField] private Sprite[] numberSprite;
        [SerializeField] private Sprite spriteX;

        [Header("Score Configuration")] 
        [SerializeField] private Transform scoreContainer;
        [SerializeField] private GameObject digitPrefab;
        [SerializeField] private float countSpeed = 0.02f;
        [SerializeField] private float baseScorePerSecond = 5f;
        [SerializeField] private float speedScoreMultiplier= 1.5f;
        
        [Header("Combo Configuration")] 
        [SerializeField] [Range(0, 50)] private int maxCombo = 30;
        [SerializeField] [Range(0, 10)] private float comboTimeLimit = 5f;
        [SerializeField] private Transform comboContainer;
    
        private int _currentCombo = 0;
        private int _targetScore = 0;
        private int _timeScore = 0;
        private int _displayScore = 0;
        private float _comboTimer = 0f;

        private float _passiveScoreAccumulator = 0f;
        private CameraScrolling _cameraScript;
        
        private readonly List<Image> _activeDigitImages = new List<Image>();
        private readonly List<Image> _activeComboImages = new List<Image>();
        private Coroutine _scoreCoroutine;

        public static ScoreSystem Instance;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        void Start()
        {
            if (Camera.main != null)  _cameraScript = Camera.main.GetComponentInParent<CameraScrolling>();
            UpdateScoreDisplay(0);
        }

        private void Update()
        {
            if (_currentCombo > 0)
            {
                _comboTimer -= Time.deltaTime;
                if  (_comboTimer <= 0f) BreakCombo();
            }
            
            float currentCamSpeed = _cameraScript ? _cameraScript.CurrentSpeed : 0f;
            float pointsThisFrame = (baseScorePerSecond + (currentCamSpeed * speedScoreMultiplier)) * Time.deltaTime;
            
            _passiveScoreAccumulator += pointsThisFrame;

            if (_passiveScoreAccumulator >= 1f)
            {
                int pointsToAdd = Mathf.FloorToInt(_passiveScoreAccumulator);
                _passiveScoreAccumulator -= pointsToAdd;
                _timeScore += pointsToAdd; 
                _targetScore += pointsToAdd;

                _scoreCoroutine ??= StartCoroutine(ScoreCoroutine());
            }
        }

        public void AddScore(int points)
        {
            _currentCombo = Mathf.Min(_currentCombo + 1, maxCombo);
            _comboTimer = comboTimeLimit;
            UpdateComboUI();
        
            int pointsToAdd = points * _currentCombo;
            _targetScore += pointsToAdd;
            print("SE AÑADIO PUNTAJE");

            if (_scoreCoroutine != null) StopCoroutine(_scoreCoroutine);
            _scoreCoroutine = StartCoroutine(ScoreCoroutine());
        }

        public void BreakCombo()
        {
            _currentCombo = 0;
            UpdateComboUI();
            print("EL COMBO SE HA ROTO");
        }

        public void SaveScoreToSession()
        {
            GameSessionData.TotalScore = _targetScore;
            GameSessionData.TimeScore = _timeScore;
        }
        
        private void UpdateComboUI()
        {
            if (_currentCombo > 1)
            {
                SoundManager.Instance.PlayComboUp(); // Reproducir el sonido de aumentar el combo
                string comboString = "X" + _currentCombo.ToString();
                while (_activeComboImages.Count < comboString.Length)
                {
                    GameObject newDigit = Instantiate(digitPrefab, comboContainer);
                    _activeComboImages.Add(newDigit.GetComponent<Image>());
                }

                foreach (var image in _activeComboImages)
                    image.gameObject.SetActive(false);

                for (int i = 0; i < comboString.Length; i++)
                {
                    if (comboString[i] == 'X')
                        _activeComboImages[i].sprite = spriteX;
                    else
                    {
                        int digitValue = comboString[i] - '0';
                        _activeComboImages[i].sprite = numberSprite[digitValue];
                    }

                    _activeComboImages[i].gameObject.SetActive(true);
                }
            }
            else
                foreach (var image in  _activeComboImages)
                    image.gameObject.SetActive(false);
        }

        private void UpdateScoreDisplay(int score)
        {
            string scoreString = score.ToString();
            while (_activeDigitImages.Count < scoreString.Length)
            {
                GameObject newDigit = Instantiate(digitPrefab, scoreContainer);
                _activeDigitImages.Add(newDigit.GetComponent<Image>());
            }

            foreach (Image img in _activeDigitImages)
                img.gameObject.SetActive(false);

            for (int i = 0; i < scoreString.Length; i++)
            {
                int digitValue = scoreString[i] - '0';
                _activeDigitImages[i].sprite = numberSprite[digitValue];
                _activeDigitImages[i].gameObject.SetActive(true);
            }
        }

        private IEnumerator ScoreCoroutine()
        {
            while (_displayScore < _targetScore)
            {
                int step = Mathf.Max(1, (_targetScore - _displayScore) / 10);
                _displayScore += step;
                UpdateScoreDisplay(_displayScore);
                yield return new WaitForSeconds(countSpeed);
            }
            _displayScore = _targetScore;
            UpdateScoreDisplay(_displayScore);

            _scoreCoroutine = null;
        }
    }
}
