using UnityEngine;

public class ReverseBlock : MapObject
{
    public override void StartStage()
    {
        Vector3 scale = transform.localScale;
        scale.x = GameConstant.flowFlatformScale[GameManager.difficulty];
        scale.z = GameConstant.flowFlatformScale[GameManager.difficulty];
        transform.localScale = scale;
    }
}