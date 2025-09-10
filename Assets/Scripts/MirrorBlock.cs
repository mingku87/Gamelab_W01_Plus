using UnityEngine;

public class MirrorBlock : MapObject
{
    public override void StartStage()
    {
        Vector3 scale = transform.localScale;
        scale.x = GameConstant.mirrorFlatformScale[GameManager.difficulty];
        scale.z = GameConstant.mirrorFlatformScale[GameManager.difficulty];
        transform.localScale = scale;
    }
}