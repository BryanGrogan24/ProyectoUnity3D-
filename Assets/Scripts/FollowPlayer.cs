using UnityEngine;

[DisallowMultipleComponent]
public sealed class FollowPlayer : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -9f);
    [SerializeField, Min(0f)] private float lookAhead = 6f;
    [SerializeField] private float lookHeight = 1f;

    [Header("Suavizado")]
    [SerializeField, Min(0.01f)] private float positionResponse = 7f;
    [SerializeField, Min(0.01f)] private float rotationResponse = 9f;

    [Header("Colisión de cámara")]
    [SerializeField, Min(0.05f)] private float terrainClearance = 0.35f;
    private readonly RaycastHit[] obstructionHits = new RaycastHit[12];

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 heading = Vector3.ProjectOnPlane(target.forward, Vector3.up).normalized;
        if (heading.sqrMagnitude < 0.01f)
            return;

        Quaternion yaw = Quaternion.LookRotation(heading, Vector3.up);
        Vector3 destination = target.position + yaw * offset;
        float positionBlend = 1f - Mathf.Exp(-positionResponse * Time.deltaTime);
        Vector3 position = Vector3.Lerp(transform.position, destination, positionBlend);
        position = KeepAboveTerrain(target.position + Vector3.up * 1.4f, position);
        Vector3 lookPoint = target.position + heading * lookAhead + Vector3.up * lookHeight;
        Vector3 lookDirection = lookPoint - position;
        if (lookDirection.sqrMagnitude < 0.001f)
            return;

        Quaternion rotation = Quaternion.LookRotation(lookDirection, Vector3.up);
        float rotationBlend = 1f - Mathf.Exp(-rotationResponse * Time.deltaTime);
        transform.SetPositionAndRotation(position, Quaternion.Slerp(transform.rotation, rotation, rotationBlend));
    }

    private Vector3 KeepAboveTerrain(Vector3 pivot, Vector3 position)
    {
        Vector3 delta = position - pivot;
        float distance = delta.magnitude;
        if (distance < terrainClearance)
            return position;

        Vector3 direction = delta / distance;
        int count = Physics.SphereCastNonAlloc(pivot, terrainClearance, direction,
            obstructionHits, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        float safeDistance = distance;
        for (int i = 0; i < count; i++)
        {
            if (obstructionHits[i].collider is TerrainCollider)
                safeDistance = Mathf.Min(safeDistance, Mathf.Max(0f, obstructionHits[i].distance - .1f));
        }
        return pivot + direction * safeDistance;
    }
}
