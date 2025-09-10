using UnityEngine;

public class SpikeController : MonoBehaviour
{
    [SerializeField] private bool isLoop = false;
    private Animator animator => GetComponent<Animator>();

    void Awake()
    {
        GameManager.Instance.OnStageStart += StartStage;
        GameManager.Instance.OnStageRestart += StartStage;

        animator.keepAnimatorStateOnDisable = true;
        animator.SetBool("isLoop", isLoop);
    }

    public void StartStage()
    {
        if (isLoop)
        {
            animator.SetBool("isLoop", isLoop);
            return;
        }

        animator.ResetTrigger("On");
        animator.SetTrigger("Reset");
    }

    public void SetOn()
    {
        animator.ResetTrigger("Reset");
        animator.SetTrigger("On");
    }
}