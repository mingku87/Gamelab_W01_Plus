using UnityEngine;

public class TeleportController : MonoBehaviour
{
    [SerializeField] private Transform tp;

    private void OnTriggerEnter(Collider other)
    {
        if (tp == null) return;
        if (GameManager.isClear) return;
        if (other.CompareTag(GameConstant.playerTag) == false) return;

        other.transform.position = other.transform.position - transform.position + tp.position;
    }
}