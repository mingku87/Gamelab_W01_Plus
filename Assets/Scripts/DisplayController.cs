using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum QuestionFlatformType
{
    Left,
    Right
}

public class DisplayController : MapObjectSingleton<DisplayController>
{
    [SerializeField] private TextMeshPro exit;
    [SerializeField] private TextMeshPro question;
    [SerializeField] private List<QuestionFlatform> questionFlatforms;
    public static List<(string, (int, List<int>))> qList;
    public static List<int> qNums = new();
    public static Dictionary<int, QuestionFlatformType> answerType = new();
    public static int qNumNow = 0;
    public static int pw = 0;

    public override void StartStage()
    {
        if (GameManager.stageType == StageType.ReverseRoom)
        {
            pw = 0;
            question.text = pw.ToString("+#;-#;0");
            exit.gameObject.SetActive(false);
            question.gameObject.SetActive(true);
            return;
        }

        qNumNow = 0;
        exit.gameObject.SetActive(true);
        question.gameObject.SetActive(false);

        exit.text = (GameManager.stageType == StageType.MathMirrorRoom) ? "Enter" : "ExIt";

        if (GameManager.stageType == StageType.MathRoom) qList = GameConstant.mathQuestions[GameManager.difficulty];
        else if (GameManager.stageType == StageType.MathMirrorRoom) qList = GameConstant.mathMirrorQuestions[GameManager.difficulty];
        else return;

        ChoooseAnswerFlatform();
        ChooseQuestionNum();
    }

    public void ShowNum(int num)
    {
        pw += num;
        question.text = pw.ToString("+#;-#;0");
    }

    private void ChoooseAnswerFlatform()
    {
        answerType.Clear();
        for (int i = 0; i < 3; i++)
        {
            int rand = Random.Range(0, 2);
            answerType[i] = rand == 0 ? QuestionFlatformType.Left : QuestionFlatformType.Right;
        }
    }

    private void ChooseQuestionNum()
    {
        qNums.Clear();
        qNums = UniqueSample(qList.Count, 3);
    }

    public void PoseQuestion()
    {
        if (qNumNow == 3)
        {
            exit.gameObject.SetActive(true);
            question.gameObject.SetActive(false);
            return;
        }

        exit.gameObject.SetActive(false);
        question.gameObject.SetActive(true);

        question.text = qList[qNums[qNumNow]].Item1;

        foreach (var qf in questionFlatforms) qf.SetText();

        qNumNow++;
    }

    public static List<int> UniqueSample(int n, int m, int? seed = null)
    {
        var rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();

        int size = n;
        var arr = new int[size];
        for (int i = 0; i < size; i++) arr[i] = i;

        for (int i = 0; i < m; i++)
        {
            int j = rng.Next(i, size);
            (arr[i], arr[j]) = (arr[j], arr[i]);
        }

        var result = new List<int>(m);
        for (int i = 0; i < m; i++) result.Add(arr[i]);
        return result;
    }
}