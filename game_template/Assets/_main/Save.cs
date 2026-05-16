using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YG;

public class Save : MonoBehaviour
{
    public static Save Instance { get; private set; }

    [SerializeField] private List<IntSave> saves = new List<IntSave>();

    private bool _hasChanges;

    private Coroutine _saveCoroutine;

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
        _saveCoroutine = StartCoroutine(SaveRoutine());
    }

    private void OnDisable()
    {
        if (_saveCoroutine != null)
        {
            StopCoroutine(_saveCoroutine);
            _saveCoroutine = null;
        }
    }

    private IEnumerator SaveRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);

            if (!_hasChanges)
                continue;

            foreach (var save in saves)
            {
                Debug.Log("key " + save.key + " value " + save.value);
                YG2.SetState(save.key, save.value);
            }

            _hasChanges = false;
        }
    }

    public void SetState(string key, int value)
    {
        int index = saves.FindIndex(x => x.key == key);

        if (index >= 0)
        {
            if (saves[index].value == value)
                return;

            IntSave temp = saves[index];
            temp.value = value;
            saves[index] = temp;
        }
        else
        {
            saves.Add(new IntSave { key = key, value = value });
        }

        _hasChanges = true;
    }
}

[System.Serializable]
public struct IntSave
{
    public string key;
    public int value;
}