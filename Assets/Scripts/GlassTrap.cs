using UnityEngine;

public class GlassTrap : MapObject
{
    [SerializeField] private GameObject effect;

    public override void StartStage()
    {
        gameObject.SetActive(GameManager.stageType == StageType.PlatformRoom || GameManager.stageType == StageType.MovingPlatformRoom);
    }

    public override void RestartStage()
    {
        StartStage();
    }

    void OnTriggerEnter(Collider other)
    {
        if (GameConstant.isPlayer(other) == false && other.CompareTag("Ground") == false) return;

        Instantiate(effect, transform.position, effect.transform.rotation);
        gameObject.SetActive(false);
    }
}