using System;
using UnityEngine;
using YG;

public class ShowerRewardedAdv : MonoBehaviour
{
    public static ShowerRewardedAdv Instance { get; private set; }

    private string _rewardId = "1";
    private Action<bool> _onRewardedResult;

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
        YG2.onRewardAdv += OnRewarded;
        YG2.onCloseAnyAdv += OnAnyAdClosed;
        YG2.onErrorRewardedAdv += OnRewardedError;
    }

    private void OnDisable()
    {
        YG2.onRewardAdv -= OnRewarded;
        YG2.onCloseAnyAdv -= OnAnyAdClosed;
        YG2.onErrorRewardedAdv -= OnRewardedError;
    }

    public void ShowRewarded(Action<bool> onResult)
    {
        _onRewardedResult = onResult;

        YG2.PauseGame(true);
        YG2.RewardedAdvShow(_rewardId);
    }

    private void OnRewarded(string id)
    {
        if (id != _rewardId)
            return;

        YG2.PauseGame(false);

        _onRewardedResult?.Invoke(true);
        _onRewardedResult = null;
    }

    private void OnAnyAdClosed()
    {
        YG2.PauseGame(false);

        _onRewardedResult?.Invoke(false);
        _onRewardedResult = null;
    }

    private void OnRewardedError()
    {
        YG2.PauseGame(false);

        _onRewardedResult?.Invoke(false);
        _onRewardedResult = null;
    }

    /* как вызывать
    public void ShowRewarded()
    {
        ShowerRewardedAdv.Instance.ShowRewarded(OnRewardedResult);
    }

    private void OnRewardedResult(bool watched)
    {
        if (watched)
        {
            Debug.Log("Реклама просмотрена, выдаём награду");

            Cell[] cells = FindObjectsByType<Cell>(FindObjectsSortMode.None);

            foreach (Cell cell in cells)
            {
                cell.ModeRewardedActive();
            }
        }
        else
        {
            Debug.Log("Реклама не была просмотрена");
        }
    }
    */
}