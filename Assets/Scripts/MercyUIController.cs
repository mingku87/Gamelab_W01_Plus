using UnityEngine;

public class MercyUIController : MapObjectSingleton<MercyUIController>
{
    [SerializeField] private GameObject mercyUI;
    [SerializeField] private GameObject notice;
    [SerializeField] private MercyPanel mercyPanel;
    [SerializeField] private GameObject receivePanel;
    private bool isPanelOn = false;
    public static Difficulty wantedDiff = Difficulty.Normal;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.M)) SetPanel(!isPanelOn);
    }

    public void SetPanel(bool isPanelOn)
    {
        this.isPanelOn = isPanelOn;

        GameManager.LockCursor(!isPanelOn);
        mercyPanel.gameObject.SetActive(isPanelOn);

        if (isPanelOn) notice.SetActive(false);
        else receivePanel.SetActive(false);
    }

    public void SendMercy(Difficulty difficulty)
    {
        notice.SetActive(true);
        mercyPanel.RecieveMercy(difficulty);
    }

    public override void ClearStage()
    {
        notice.SetActive(false);
    }

    public override void RestartStage()
    {
        SetPanel(false);
    }

    public void SetWantedDiff(int diff) => wantedDiff = (Difficulty)diff;
}