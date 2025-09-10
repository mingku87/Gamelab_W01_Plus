using UnityEngine;

public class QuestionFlatformTrigger : MapObject
{
    [SerializeField] private GameObject flatform;
    [SerializeField] private GameObject effect;

    void OnTriggerEnter(Collider other)
    {
        if (GameConstant.isPlayer(other) == false) return;

        Instantiate(effect, transform.position, effect.transform.rotation);
        flatform.SetActive(false);
    }
}