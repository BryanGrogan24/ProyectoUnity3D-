using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody))]
public sealed class RockObstacle : MonoBehaviour
{
    [Header("Impacto")]
    [SerializeField, Range(0f, 1f)] private float speedLoss = 0.35f;
    [SerializeField, Min(0f)] private float minimumImpactSpeed = 2f;
    private bool appliedImpact;
    private bool damageConsumed;

    public bool TryConsumeDamage()
    {
        if (damageConsumed)
            return false;

        damageConsumed = true;
        return true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (appliedImpact || collision.relativeVelocity.sqrMagnitude < minimumImpactSpeed * minimumImpactSpeed)
            return;

        if (collision.rigidbody != null && collision.rigidbody.TryGetComponent(out PlayerController player))
        {
            appliedImpact = true;
            player.ApplyRockImpact(speedLoss);
        }
    }
}
