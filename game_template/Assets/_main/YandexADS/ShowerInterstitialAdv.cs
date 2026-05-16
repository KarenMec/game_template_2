using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using YG;

public class ShowerInterstitialAdv : MonoBehaviour
{
    public static ShowerInterstitialAdv Instance { get; private set; }

    [Header("Auto Interstitial")]
    [SerializeField] private float _intervalSeconds = 60f;

    [Header("Window Interstitial")]
    [SerializeField] private GameObject _objectTimer;
    [SerializeField] private GameObject _objectTextPausa;
    [SerializeField] private TMP_Text _textTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        YG2.onCloseAnyAdv += OnAnyAdClosed; // закрытие любой рекламы (interstitial или rewarded)
        YG2.onErrorInterAdv += OnInterError; // ошибка при открытии рекламы

    }

    private void OnDisable()
    {

        YG2.onCloseAnyAdv -= OnAnyAdClosed;
        YG2.onErrorInterAdv -= OnInterError;
    }

    private void Start()
    {
        StartCoroutine(AutoShow());
    }

    private IEnumerator AutoShow()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(_intervalSeconds);

            StartCoroutine(ShowInterstitialWithTimer());

            break;
        }
    }

    private IEnumerator ShowInterstitialWithTimer()
    {
        int timer = 2;

        _objectTimer.SetActive(true);
        _textTimer.text = "РЕКЛАМА ЧЕРЕЗ " + timer + "...";

        while (timer > 0)
        {
            if (_textTimer != null)
                _textTimer.text = "РЕКЛАМА ЧЕРЕЗ " + timer + "...";

            yield return new WaitForSecondsRealtime(1f);
            timer--;
        }

        _objectTimer.SetActive(false);

        SetPause(true);

        YG2.InterstitialAdvShow();
    }

    private void SetPause(bool x)
    {
        _objectTextPausa.SetActive(x);
        YG2.PauseGame(x);
    }

    private void OnAnyAdClosed()
    {
        SetPause(false);
        StartCoroutine(AutoShow());
    }

    private void OnInterError()
    {
        SetPause(false);
        StartCoroutine(AutoShow());
    }
}
