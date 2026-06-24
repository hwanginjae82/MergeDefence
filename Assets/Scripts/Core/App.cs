using System.Collections;
using UnityEngine;

public class App : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    IEnumerator Start()
    {
        var task = TableManager.Instance.InitAsync();
        yield return new WaitUntil(() => task.IsCompleted);

        if (task.IsFaulted)
        {
            Debug.LogError($"테이블 초기화 실패: {task.Exception}");
            yield break;
        }

        GameManager.Instance.StartGame(1);
    }
}
