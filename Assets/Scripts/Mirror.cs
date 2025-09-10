using UnityEngine;

public class Mirror : MapObjectInteratable
{
    [SerializeField] private Renderer rd;
    [SerializeField] private Material basic;
    [SerializeField] private Material glass;

    public override void StartStage()
    {
        rd.material = basic;
    }

    public override void SetOn()
    {
        rd.material = glass;
    }
}