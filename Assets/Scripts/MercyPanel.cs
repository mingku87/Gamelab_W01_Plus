using UnityEngine;
using UnityEngine.UI;

public class MercyPanel : MapObjectSingleton<MercyPanel>
{
    [SerializeField] private GameObject normalMercy;
    [SerializeField] private GameObject easyMercy;

    private Color32 setOnColor = new Color32(255, 255, 255, 255);
    private Color32 setOffColor = new Color32(80, 80, 80, 255);

    public override void RestartStage()
    {
        if (GameManager.difficulty == Difficulty.Hard) return;
        SetImage(normalMercy, false);
        if (GameManager.difficulty == Difficulty.Normal) return;
        SetImage(easyMercy, false);
    }

    public override void ClearStage()
    {
        SetImage(normalMercy, false);
        SetImage(easyMercy, false);
    }

    public void RecieveMercy(Difficulty difficulty)
    {
        if (difficulty == Difficulty.Normal) SetImage(normalMercy, true);
        else SetImage(easyMercy, true);
    }

    private void SetImage(GameObject go, bool isOn)
    {
        go.GetComponent<Image>().color = isOn ? setOnColor : setOffColor;
        go.GetComponent<Button>().interactable = isOn;
    }
}