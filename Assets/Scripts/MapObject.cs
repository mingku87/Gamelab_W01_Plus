using System.Collections.Generic;
using UnityEngine;

public class MapObject : MonoBehaviour
{
    [SerializeField] private List<StageType> enableStageTypes = new();

    protected virtual void Awake()
    {
        GameManager.Instance.OnStageStart += StartStage;
        GameManager.Instance.OnStageRestart += RestartStage;
        GameManager.Instance.OnStageClear += ClearStage;
    }

    public virtual void StartStage()
    {
        if (enableStageTypes.Contains(StageType.Default)) return;
        gameObject.SetActive(enableStageTypes.Contains(GameManager.stageType));
    }

    public virtual void RestartStage() => StartStage();
    public virtual void ClearStage() { }
}