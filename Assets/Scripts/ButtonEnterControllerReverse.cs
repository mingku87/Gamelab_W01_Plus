using System.Collections.Generic;
using UnityEngine;

public class ButtonEnterControllerReverse : MapObjectInteratable
{
    [SerializeField] private GameObject notice;
    [SerializeField] private List<SpikeController> spikes;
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

        if (DisplayController.pw == 3) foreach (SpikeController spike in spikes) spike.gameObject.SetActive(false);
        else foreach (SpikeController spike in spikes) spike.SetOn();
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