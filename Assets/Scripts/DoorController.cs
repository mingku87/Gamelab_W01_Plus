using UnityEngine;

public enum DoorType
{
    Enter,
    Exlt
}

public class DoorController : MapObjectInteratable
{
    [SerializeField] private DoorType doorType;
    private bool canInteract = false;

    private void Update()
    {
        if (doorType == DoorType.Exlt) return;
        if (Input.GetKeyDown(KeyCode.E) && canInteract) SetOn();
    }

    public override void StartStage()
    {
        if (doorType == DoorType.Enter) return;
        base.StartStage();
    }

    public override void RestartStage() => Reset();

    public override void SetOn()
    {
        base.SetOn();
        if (doorType == DoorType.Enter) GameManager.Instance.StartStage();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameConstant.playerTag) == false) return;
        canInteract = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(GameConstant.playerTag) == false) return;
        canInteract = false;
    }
}