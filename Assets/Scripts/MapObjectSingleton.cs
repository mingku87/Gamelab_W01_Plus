public abstract class MapObjectSingleton<T> : SingletonObject<T> where T : SingletonObject<T>
{
    protected override void Awake()
    {
        base.Awake();

        GameManager.Instance.OnStageStart += StartStage;
        GameManager.Instance.OnStageRestart += RestartStage;
        GameManager.Instance.OnStageClear += ClearStage;
    }

    public virtual void StartStage() { }
    public virtual void RestartStage() => StartStage();
    public virtual void ClearStage() { }
}