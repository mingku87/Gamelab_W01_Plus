using UnityEngine;

public class FlowMovingFlatform : MapObjectInteratable
{
    [SerializeField] private int num;
    [SerializeField] private GameObject flatform;
    private bool isOn = false;
    private Vector3 startPos;

    protected override void Awake()
    {
        base.Awake();

        startPos = flatform.transform.position;
    }

    void Update()
    {
        if (isOn)
        {
            float speed = flatform.transform.position.y > 0 ? GameConstant.flowLimitSpeed[GameManager.difficulty] : GameConstant.flowFlatformSpeed[num];
            flatform.transform.position += Vector3.up * speed * Time.deltaTime;
        }
    }

    public override void SetOn()
    {
        isOn = true;
    }

    public override void StartStage()
    {
        base.StartStage();

        isOn = false;
        flatform.transform.position = startPos;
    }

    public override void RestartStage()
    {
        StartStage();
    }
}