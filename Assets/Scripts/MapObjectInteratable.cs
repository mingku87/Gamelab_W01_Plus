using UnityEngine;

public class MapObjectInteratable : MapObject
{
    private Animator animator;
    protected override void Awake()
    {
        base.Awake();
        animator = GetComponent<Animator>();
    }

    public override void StartStage()
    {
        base.StartStage();
        Reset();
    }

    public virtual void SetOn()
    {
        if (animator == null) return;

        animator.ResetTrigger(GameConstant.setOffTrigger);
        animator.ResetTrigger(GameConstant.resetTrigger);
        animator.SetTrigger(GameConstant.setOnTrigger);
    }

    public virtual void SetOff()
    {
        if (animator == null) return;

        animator.ResetTrigger(GameConstant.setOnTrigger);
        animator.ResetTrigger(GameConstant.resetTrigger);
        animator.SetTrigger(GameConstant.setOffTrigger);
    }

    public virtual void Reset()
    {
        if (animator == null) return;

        animator.ResetTrigger(GameConstant.setOnTrigger);
        animator.ResetTrigger(GameConstant.setOffTrigger);
        animator.SetTrigger(GameConstant.resetTrigger);
    }
}