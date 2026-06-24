using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveController : MonoBehaviour
{
    private int _currentStage;
    private int _currentWave;
    private int _totalWaves;

    public void StartStage(int stage)
    {
        _currentStage = stage;
        _currentWave = 0;

        StageInfo info = TableManager.Instance.Stage.GetByStage(stage);
        if (info == null)
        {
            Debug.LogError($"스테이지 정보 없음: {stage}");
            return;
        }
        _totalWaves = info.WaveCount;
        Debug.Log($"스테이지 {stage} - 총 {_totalWaves}웨이브");
        StartCoroutine(RunNextWave());
    }

    IEnumerator RunNextWave()
    {
        _currentWave++;
        if (_currentWave > _totalWaves)
        {
            Debug.Log($"스테이지 {_currentStage} 클리어!");
            yield break;
        }

        Debug.Log($"웨이브 {_currentWave} 시작");
        List<WaveSpawnInfo> spawns = TableManager.Instance.WaveSpawn.GetByWave(_currentStage, _currentWave);

        foreach (WaveSpawnInfo spawn in spawns)
            StartCoroutine(RunSpawnGroup(spawn));

        yield return new WaitForSeconds(GetWaveDuration(spawns) + 3f);
        StartCoroutine(RunNextWave());
    }

    IEnumerator RunSpawnGroup(WaveSpawnInfo spawn)
    {
        yield return new WaitForSeconds(spawn.Delay);

        for (int i = 0; i < spawn.Count; i++)
        {
            EnemyManager.Instance.SpawnEnemy(spawn.MonsterId);
            if (i < spawn.Count - 1)
                yield return new WaitForSeconds(spawn.Interval);
        }
    }

    float GetWaveDuration(List<WaveSpawnInfo> spawns)
    {
        float max = 0f;
        foreach (var s in spawns)
            max = Mathf.Max(max, s.Delay + s.Interval * s.Count);
        return max;
    }
}
