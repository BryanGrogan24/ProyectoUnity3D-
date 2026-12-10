using UnityEngine;

public sealed class RaceRoute : MonoBehaviour
{
    [SerializeField] private Vector3[] centerline;

    public void SetCenterline(Vector3[] points) => centerline = points;

    public bool TryGetAhead(Vector3 position, Vector3 carForward, float distance,
        out Vector3 point, out Vector3 across)
    {
        point = default;
        across = default;
        if (centerline == null || centerline.Length < 3)
            return false;

        Vector3 local = transform.InverseTransformPoint(position);
        int nearest = 0;
        float closest = float.PositiveInfinity;
        for (int i = 0; i < centerline.Length; i++)
        {
            float squared = (local - centerline[i]).sqrMagnitude;
            if (squared < closest)
            {
                closest = squared;
                nearest = i;
            }
        }

        int count = centerline.Length;
        Vector3 tangent = centerline[(nearest + 1) % count] - centerline[(nearest + count - 1) % count];
        int direction = Vector3.Dot(transform.TransformDirection(tangent), carForward) >= 0f ? 1 : -1;
        int current = nearest;
        for (int step = 0; step < count; step++)
        {
            int next = (current + direction + count) % count;
            Vector3 delta = centerline[next] - centerline[current];
            float length = delta.magnitude;
            if (length > 0.001f && distance <= length)
            {
                point = transform.TransformPoint(centerline[current] + delta * (distance / length));
                across = Vector3.Cross(Vector3.up, transform.TransformDirection(delta)).normalized;
                return true;
            }
            distance -= length;
            current = next;
        }
        return false;
    }
}
