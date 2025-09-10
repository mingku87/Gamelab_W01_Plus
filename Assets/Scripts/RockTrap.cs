using UnityEngine;

public class RockTrap : MonoBehaviour
{
    [SerializeField] private bool isMove;
    [SerializeField] private Rigidbody rb;
    private bool isFalling = false;

    void FixedUpdate()
    {
        if (isMove == false) return;

        if (!isFalling) rb.AddForce(0, 0, -10);
        else rb.AddForce(Vector3.down * 10, ForceMode.Acceleration);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FallTrigger")) isFalling = true;
        if (other.CompareTag(GameConstant.playerTag) == false) return;

        PlayerController.Instance.Die();
    }
}