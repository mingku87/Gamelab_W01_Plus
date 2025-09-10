using UnityEngine;

public class DoorCloseTrigger : MonoBehaviour
{
    [SerializeField] private DoorType doorType;
    [SerializeField] private DoorController door;

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(GameConstant.playerTag) == false) return;

        door.SetOff();
        if (doorType == DoorType.Exlt) GameManager.Instance.ClearStage();
    }
}