using UnityEngine;

[DisallowMultipleComponent]
public sealed class CrystalPickupSaiganov : MonoBehaviour
{
    [SerializeField] private ParticleSystem pickupEffect;

    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        collected = true;
        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
