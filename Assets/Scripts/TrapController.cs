using UnityEngine;

public class TrapController : MapObject
{
    [SerializeField] private Animator animator;

    public override void RestartStage()
    {
        animator.ResetTrigger(GameConstant.setOnTrigger);
        animator.ResetTrigger(GameConstant.setOffTrigger);
        animator.SetTrigger(GameConstant.resetTrigger);
    }

    public void Open()
    {
        animator.ResetTrigger(GameConstant.setOffTrigger);
        animator.ResetTrigger(GameConstant.resetTrigger);
        animator.SetTrigger(GameConstant.setOnTrigger);
    }

    public void Close()
    {
        animator.ResetTrigger(GameConstant.setOnTrigger);
        animator.ResetTrigger(GameConstant.resetTrigger);
        animator.SetTrigger(GameConstant.setOffTrigger);
    }
}