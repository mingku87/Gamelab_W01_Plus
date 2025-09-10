using UnityEngine;

public class ButtonControllerReverse : MapObjectInteratable
{
    [SerializeField] private int num;
    [SerializeField] private GameObject notice;
    [SerializeField] private DisplayController display;
    private bool canInteract = false;

    public override void StartStage()
    {
        base.StartStage();
        canInteract = false;
    }

    public override void RestartStage()
    {
        StartStage();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) PressButton();
    }
    void PressButton()
    {
        if (!canInteract) return;

        SetOn();
        display.ShowNum(num);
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