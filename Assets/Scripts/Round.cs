using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Round : MonoBehaviour
{
    [Header("UI - Элементы интерфейса")]
    [SerializeField] private GameObject _hudPanel;
    [SerializeField] private TMP_Text _scoreLabel;
    [SerializeField] private Slider _timeSlider;
    [SerializeField] private GameObject _reloadLabel;
    [SerializeField] private AmmoView _ammoView;
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _resultsPanel;
    [SerializeField] private TMP_Text _resultsText;

    [Header("Настройки раунда")]
    [SerializeField] private float _roundDuration = 30f;
    [SerializeField] private int _maxAmmoCount = 6;
    [SerializeField] private float _reloadDuration = 1f;
    [SerializeField] private AudioSource _sfxSource; // Для паузы эффектов

    // Внутренние переменные (счетчики и флаги)
    private int _scoreCount = 0;
    private int _ammoCount;
    private int _shotCount = 0;
    private int _hitCount = 0;
    private float _timeLeft;
    
    private bool _isReloading = false;
    private bool _isPaused = false;
    private bool _isRoundActive = false;
    
    // Ссылка на корутину перезарядки (по требованиям задания)
    private Coroutine _reloadCoroutine;

    // Свойство, которое проверяет скрипт Shooter (можно ли стрелять)
    public bool CanShoot => _isRoundActive && !_isPaused && !_isReloading && _ammoCount > 0;

    public void StartRound()
    {
        // Включаем HUD и сбрасываем все счетчики
        _hudPanel.SetActive(true);
        _scoreCount = 0;
        _shotCount = 0;
        _hitCount = 0;
        _ammoCount = _maxAmmoCount;
        _timeLeft = _roundDuration;
        _isRoundActive = true;
        _isPaused = false;
        
        // На всякий случай возвращаем время (если игра была на паузе)
        Time.timeScale = 1f; 

        // Обновляем интерфейс
        _scoreLabel.text = "Счёт: 0";
        _timeSlider.maxValue = _roundDuration;
        _timeSlider.value = _timeLeft;
        _ammoView.UpdateAmmo(_ammoCount);
    }

    private void Update()
    {
        // Если раунд не идет или игра на паузе — ничего не тикает
        if (!_isRoundActive || _isPaused) return;

        // Отсчет времени
        _timeLeft -= Time.deltaTime;
        _timeSlider.value = _timeLeft;

        // Конец раунда
        if (_timeLeft <= 0) 
        {
            EndRound();
        }

        // Перезарядка по клавише R
        if (Input.GetKeyDown(KeyCode.R)) 
        {
            StartReload();
        }
    }

    public void AddScore()
    {
        _scoreCount += 10;
        _scoreLabel.text = $"Счёт: {_scoreCount}";
    }

    public void RegisterShot(bool isHit)
    {
        _shotCount++;
        if (isHit) _hitCount++;
        
        _ammoCount--;
        _ammoView.UpdateAmmo(_ammoCount);
    }

    public void StartReload()
    {
        // Нельзя перезаряжаться, если уже перезаряжаемся, патроны полные, или игра на паузе
        if (_isReloading || _ammoCount == _maxAmmoCount || !_isRoundActive || _isPaused) return;
        
        _reloadCoroutine = StartCoroutine(ReloadRoutine());
    }

    private IEnumerator ReloadRoutine()
    {
        _isReloading = true;
        _reloadLabel.SetActive(true);
        
        // Ждем 1 секунду (время из инспектора)
        yield return new WaitForSeconds(_reloadDuration);
        
        _ammoCount = _maxAmmoCount;
        _ammoView.UpdateAmmo(_ammoCount);
        _reloadLabel.SetActive(false);
        
        _isReloading = false;
        _reloadCoroutine = null; // Обнуляем ссылку после завершения
    }

    public void TogglePause()
    {
        if (!_isRoundActive) return;
        
        _isPaused = !_isPaused;
        _pausePanel.SetActive(_isPaused);
        
        // Скрываем HUD, когда открыта пауза (чтобы он не налезал)
        _hudPanel.SetActive(!_isPaused); 
        
        if (_isPaused)
        {
            Time.timeScale = 0f; // Останавливаем время
            if (_sfxSource != null) _sfxSource.Pause(); // Глушим эффекты
        }
        else
        {
            Time.timeScale = 1f; // Запускаем время
            if (_sfxSource != null) _sfxSource.UnPause(); // Включаем эффекты
        }
    }

    public void EndRound()
    {
        _isRoundActive = false;
        _hudPanel.SetActive(false);
        _resultsPanel.SetActive(true);
        
        // Считаем точность (защита от деления на ноль, если не было выстрелов)
        float accuracy = _shotCount > 0 ? ((float)_hitCount / _shotCount) * 100f : 0f;
        
        _resultsText.text = $"Очки: {_scoreCount}\nТочность: {Mathf.RoundToInt(accuracy)}%";
    }
}