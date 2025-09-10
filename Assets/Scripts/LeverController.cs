
using UnityEngine;

public class LeverController : MapObjectInteratable
{
    [SerializeField] private DoorController door;
    [SerializeField] private GameObject notice;
    private bool canInteract = false;
    private bool isPulled = false;

    void Update()
    {
        if (canInteract && Input.GetKeyUp(KeyCode.E)) SetLever(!isPulled);
    }

    public override void StartStage()
    {
        base.StartStage();

        Reset();
        isPulled = false;
    }

    public override void RestartStage()
    {
        StartStage();
    }

    private void SetLever(bool isPulled)
    {
        this.isPulled = isPulled;

        if (isPulled) SetOn();
        else SetOff();

        if (isPulled) door.SetOn();
        else door.SetOff();

        if (isPulled) NPC.Instance.PrintRandomOpenDoorMessage();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameConstant.playerTag) == false) return;

        canInteract = true;
        notice.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(GameConstant.playerTag) == false) return;

        canInteract = false;
        notice.SetActive(false);
    }
}