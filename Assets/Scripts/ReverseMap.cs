using UnityEngine;

public class ReverseMap : MapObject
{
    public override void StartStage()
    {
        if (GameManager.stageType == StageType.ReverseRoom) transform.localRotation = Quaternion.Euler(0, 0, 180);
        else transform.localRotation = Quaternion.Euler(0, 0, 0);
    }
}