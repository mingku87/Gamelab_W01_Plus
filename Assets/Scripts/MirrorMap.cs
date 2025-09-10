using UnityEngine;

public class MirrorMap : MapObject
{
    public override void StartStage()
    {
        if (GameManager.stageType == StageType.MathMirrorRoom) transform.rotation = Quaternion.Euler(0, 180, 0);
        else transform.rotation = Quaternion.Euler(0, 0, 0);
    }
}