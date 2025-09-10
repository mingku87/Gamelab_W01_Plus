using UnityEngine;

public class FlowFlatform : MapObjectInteratable
{
    [SerializeField] private GameObject flatform;

    public override void StartStage()
    {
        base.StartStage();

        Reset();

        Vector3 scale = flatform.transform.localScale;
        scale.x = GameConstant.flowFlatformScale[GameManager.difficulty];
        scale.z = GameConstant.flowFlatformScale[GameManager.difficulty];
        flatform.transform.localScale = scale;
    }

    public override void RestartStage()
    {
        StartStage();
    }
}