using UnityEngine;
using YG;

public class LanguageInit : MonoBehaviour
{
    private void Awake()
    {
        string sdkLang = YG2.envir.language;

        // Даже если язык не ru — игра осознанно работает на русском
        Debug.Log("Detected SDK language: " + sdkLang);

        SetRussian();
    }

    private void SetRussian()
    {
        // Ничего не делаем — вся игра и так на русском
        // Главное: факт автоопределения языка через SDK
    }
}
