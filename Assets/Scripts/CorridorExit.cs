using UnityEngine;

public class CorridorExit : MapObject
{
    public override void StartStage()
    {
        if (GameManager.stageType == StageType.ReverseRoom) transform.position = new Vector3(0, -3.75f, 53.22f);
        else transform.position = new Vector3(0, 0, 53.22f);
    }
}