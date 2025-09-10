using TMPro;
using UnityEngine;
using System.Threading.Tasks;

public class UIMAnager : SingletonObject<UIMAnager>
{
    [SerializeField] private TextMeshProUGUI resetCountText;
    [SerializeField] private GameObject fadeOut;
    [SerializeField] private GameObject openDoorUI;
    private Animator fadeOutAnimator => fadeOut.GetComponent<Animator>();
    public static bool isFadeOutWorking = false;
    public static int fadeOutTime;


    protected override void Awake()
    {
        base.Awake();
        GameManager.Instance.OnStageStart += StartStage;
        GameManager.Instance.OnStageRestart += Reset;
        foreach (AnimationClip clip in fadeOutAnimator.runtimeAnimatorController.animationClips)
            if (clip.name == "FadeOut") fadeOutTime = (int)(clip.length / fadeOutAnimator.speed * 1000);
    }

    public void StartStage()
    {
    }

    public void Reset()
    {
        resetCountText.text = GameManager.ResetCountTotal.ToString();
    }

    async public void FadeOut()
    {
        if (isFadeOutWorking) return;

        isFadeOutWorking = true;
        fadeOutAnimator.SetTrigger("FadeOut");

        await Task.Delay(fadeOutTime);
        isFadeOutWorking = false;
    }

    async public void OpenDoor()
    {
        openDoorUI.SetActive(true);
        await Task.Delay(1500);
        openDoorUI.SetActive(false);
    }
}