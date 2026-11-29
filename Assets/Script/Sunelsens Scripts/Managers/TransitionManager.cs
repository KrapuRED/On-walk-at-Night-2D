using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance;
    private bool _isTransitioning = false;
    public event Action<string> OnSceneChanged;
    [SerializeField] private Image _transitionImage;
    [SerializeField] private float _transitionDuration;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void LoadScene(string sceneName)
    {
        if (!_isTransitioning)
        {
            StartCoroutine(LoadSceneRoutine(sceneName));
        }
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        _isTransitioning = true;

        yield return _transitionImage.DOFade(1f, _transitionDuration).WaitForCompletion();
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        while (!operation.isDone)
        {
            yield return null;
        }
        OnSceneChanged?.Invoke(sceneName);
        yield return _transitionImage.DOFade(0f, _transitionDuration).WaitForCompletion();

        _isTransitioning = false;
    }
}
