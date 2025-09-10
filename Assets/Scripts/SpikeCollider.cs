using UnityEngine;

public class SpikeCollider : MonoBehaviour
{
    [SerializeField] private GameObject rockEffect;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameConstant.playerTag)) PlayerController.Instance.Die();
        else if (other.CompareTag("Rock"))
        {
            Destroy(other.gameObject);
            Instantiate(rockEffect, other.transform.position, rockEffect.transform.rotation);
        }
    }
}