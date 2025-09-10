using System.Collections;
using TMPro;
using UnityEngine;

public class QuestionFlatform : MapObject
{
    [SerializeField] private int num;
    [SerializeField] private QuestionFlatformType type;
    [SerializeField] private GameObject trigger;
    [SerializeField] private GameObject effect;
    [SerializeField] private TextMeshPro text;
    private bool hasInteract = false;

    public override void StartStage()
    {
        StopAllCoroutines();
        base.StartStage();
        hasInteract = false;

        text.gameObject.SetActive(false);
    }

    public void SetText()
    {
        if (DisplayController.qNumNow != num) return;

        text.gameObject.SetActive(true);

        if (DisplayController.answerType[num] == type)
        {
            trigger.SetActive(false);
            text.text = DisplayController.qList[DisplayController.qNums[num]].Item2.Item1.ToString();
            return;
        }

        trigger.SetActive(true);
        int i = Random.Range(0, DisplayController.qList[DisplayController.qNums[num]].Item2.Item2.Count);
        text.text = DisplayController.qList[DisplayController.qNums[num]].Item2.Item2[i].ToString();
    }

    void OnTriggerEnter(Collider other)
    {
        if (hasInteract == true) return;
        if (GameConstant.isPlayer(other) == false) return;

        hasInteract = true;

        if (num < 0 || DisplayController.answerType[num] == type)
        {
            DisplayController.Instance.PoseQuestion();
            StartCoroutine(SetFalse());
            return;
        }

        gameObject.SetActive(false);
    }

    private IEnumerator SetFalse()
    {
        yield return new WaitForSeconds(GameConstant.flatformDestroyTime[GameManager.difficulty]);

        Instantiate(effect, transform.position, effect.transform.rotation);
        gameObject.SetActive(false);
    }
}