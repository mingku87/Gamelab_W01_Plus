using System.Collections;
using TMPro;
using UnityEngine;
using System.Threading.Tasks;

public class NPC : MapObjectSingleton<NPC>
{
    [SerializeField] private TextMeshProUGUI msgText;
    [SerializeField] private Animator animator;

    private float charsPerSecond = 30f;
    private Coroutine typing;

    async public void StartGame()
    {
        GameManager.canMove = false;

        typing = null;
        await Task.Delay(1000);

        for (int i = 0; i < GameConstant.startGameMsg.Count; i++)
        {
            PrintMessage(GameConstant.startGameMsg[i]);
            await Task.Delay(2600);
        }

        GameManager.canMove = true;
    }

    public override void StartStage()
    {
        PrintMessage(GameConstant.startMsg[GameManager.stageType]);
    }

    public override void RestartStage()
    {
        if (GameManager.isChangingDiff)
        {
            PrintRandomChangeDiffMessage();
            return;
        }

        switch (GameManager.ResetCount)
        {
            case GameConstant.diffNormalResetCount:
                PrintRandomDiffMessage(Difficulty.Normal);
                MercyUIController.Instance.SendMercy(Difficulty.Normal);
                break;
            case GameConstant.diffEasyResetCount:
                PrintRandomDiffMessage(Difficulty.Easy);
                MercyUIController.Instance.SendMercy(Difficulty.Easy);
                break;
            default:
                PrintRandomDeadMessage(); break;
        }
    }

    public override void ClearStage()
    {
        if (GameManager.stage == GameConstant.stageNum.Count - 1) ClearGame();
        else PrintMessage(GameConstant.stageClearMsg[Random.Range(0, GameConstant.stageClearMsg.Count)]);
    }

    public void PrintRandomOpenDoorMessage()
    {
        PrintMessage(GameConstant.openDoorMsg[Random.Range(0, GameConstant.openDoorMsg.Count)]);
    }

    public void PrintRandomDeadMessage()
    {
        if (GameManager.ResetCount == GameConstant.hintResetCount)
        {
            PrintMessage(GameConstant.hintMsg[GameManager.stageType]);
            return;
        }

        PrintMessage(GameConstant.deadMsg[Random.Range(0, GameConstant.deadMsg.Count)]);
    }

    public void PrintRandomDiffMessage(Difficulty difficulty)
    {
        PrintMessage(GameConstant.diffMsg[difficulty][Random.Range(0, GameConstant.diffMsg[difficulty].Count)]);
    }

    public void PrintRandomChangeDiffMessage()
    {
        PrintMessage(GameConstant.changeDiffMsg[Random.Range(0, GameConstant.changeDiffMsg.Count)]);
    }

    public void PrintMessage(string msg)
    {
        if (typing != null) StopCoroutine(typing);
        typing = StartCoroutine(TypeRoutine(msg));
    }

    async public void ClearGame()
    {
        GameManager.canMove = false;

        typing = null;
        await Task.Delay(200);

        for (int i = 0; i < GameConstant.clearGameMsg.Count; i++)
        {
            PrintMessage(GameConstant.clearGameMsg[i]);
            await Task.Delay(2600);
        }

        GameManager.canMove = true;
    }

    private IEnumerator TypeRoutine(string pendingText)
    {
        animator.SetTrigger("Print");

        msgText.text = pendingText;
        msgText.ForceMeshUpdate();
        msgText.maxVisibleCharacters = 0;

        yield return new WaitForSeconds(0.4f);

        int total = msgText.textInfo.characterCount;
        float delay = 1f / Mathf.Max(1f, charsPerSecond);

        for (int i = 0; i < total; i++)
        {
            msgText.maxVisibleCharacters = i + 1;
            yield return new WaitForSeconds(delay);
        }

        typing = null;
    }
}