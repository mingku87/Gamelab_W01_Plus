using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class RockSpawner : MapObject
{
    [SerializeField] private GameObject rock;
    private List<GameObject> rocks = new();

    public override void StartStage()
    {
        if (GameManager.stageType != StageType.RockRoom) return;

        StopAllCoroutines();

        foreach (var rock in rocks) if (rock != null) Destroy(rock);
        rocks.Clear();

        StartCoroutine(SpawnRock());
    }

    public override void RestartStage()
    {
        StartStage();
    }

    public override void ClearStage()
    {
        StopAllCoroutines();
        foreach (var rock in rocks) if (rock != null) Destroy(rock);
    }

    private IEnumerator SpawnRock()
    {
        while (true)
        {
            GameObject go = Instantiate(rock, transform.position, rock.transform.rotation);
            rocks.Add(go);
            yield return new WaitForSeconds(GameConstant.rockSpawnTime[GameManager.difficulty]);
        }
    }
}