using UnityEngine;

public class ButtonController : MapObjectInteratable
{
    [SerializeField] private GameObject notice;
    [SerializeField] private Renderer rd;
    [SerializeField] private Material red;
    [SerializeField] private Material green;
    [SerializeField] private MapObjectInteratable trap;
    [SerializeField] private MapObjectInteratable trapMirror;
    [SerializeField] private MapObjectInteratable mirror;
    private bool isPressed = false;
    private bool canInteract = false;

    public override void StartStage()
    {
        base.StartStage();

        isPressed = false;
        canInteract = false;
        rd.material = red;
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
        if (isPressed || !canInteract) return;

        isPressed = true;
        SetOn();
        rd.material = green;
        trap.SetOn();
        if (trapMirror != null) trapMirror.SetOn();
        if (GameManager.stageType == StageType.MirrorRoom) mirror.SetOn();
        notice.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameConstant.playerTag) == false || isPressed) return;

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