using System;
using UnityEngine;
using System.Threading.Tasks;
using System.Collections.Generic;

public enum Difficulty
{
    Hard,
    Normal,
    Easy
}

public class GameManager : SingletonObject<GameManager>
{
    public static int stage;
    public static StageType stageType => GameConstant.stageNum[stage];
    public static Difficulty difficulty;
    public static int ResetCountTotal;
    public static int ResetCount;
    public static bool isChangingDiff = false;
    public static bool isPlaying = false;
    public static bool isClearStage = false;
    public static bool isClear = false;
    public static bool canMove = true;
    public event Action OnStageStart;
    public event Action OnStageRestart;
    public event Action OnStageClear;
    public static Dictionary<int, Difficulty> clearDiff = new() { { 0, Difficulty.Hard }, { 1, Difficulty.Normal }, { 2, Difficulty.Easy } };

    void Start()
    {
        Initialize();
        NPC.Instance.StartGame();
    }

    public void Initialize()
    {
        LockCursor(true);
        stage = 0;
        ResetCountTotal = 0;
        ResetCount = 0;
    }

    public static void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
        canMove = locked;
    }

    async public void StartStage()
    {
        if (isClear) return;

        isClearStage = false;
        canMove = false;
        OnStageStart?.Invoke();
        await Task.Delay(1500);
        canMove = true;
    }

    public void ClearStage()
    {
        if (isClearStage) return;
        if (isClear) return;

        isClearStage = true;
        clearDiff[stage] = difficulty;
        difficulty = Difficulty.Hard;
        ResetCount = 0;
        OnStageClear?.Invoke();
        stage++;
        DoorOpenTrigger.hasTrigged = false;

        if (stage == GameConstant.stageNum.Count) ClearGame();
    }

    public void ChangeDifficulty()
    {
        if (difficulty == MercyUIController.wantedDiff) return;

        difficulty = MercyUIController.wantedDiff;
        isChangingDiff = true;
        RestartStage();
    }

    public void ClearGame()
    {
        isClear = true;
    }

    async public void RestartStage()
    {
        ResetCountTotal++;
        ResetCount++;
        UIMAnager.Instance.FadeOut();
        canMove = false;
        await Task.Delay(UIMAnager.fadeOutTime / 2);
        OnStageRestart?.Invoke();
        await Task.Delay(UIMAnager.fadeOutTime / 2);
        canMove = true;
        isChangingDiff = false;
    }
}