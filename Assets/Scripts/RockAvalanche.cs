using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class RockAvalanche : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PlayerController player;
    [SerializeField] private Rigidbody rockPrefab;
    [SerializeField] private Collider roadSurface;
    [SerializeField] private RaceRoute route;
    [SerializeField] private LayerMask roadMask;

    [Header("Oleadas")]
    [SerializeField, Min(0.1f)] private float timeBetweenAvalanches = 9f;
    [SerializeField, Min(0.1f)] private float avalancheDuration = 3.5f;
    [SerializeField, Min(0.05f)] private float spawnInterval = 0.35f;
    [SerializeField, Min(0.1f)] private float rockLifetime = 9f;

    [Header("Zona de caída")]
    [SerializeField, Min(0f)] private float forwardDistance = 25f;
    [SerializeField, Min(0f)] private float roadWidth = 9f;
    [SerializeField, Min(0.1f)] private float spawnHeight = 7f;
    [SerializeField, Min(0.1f)] private float minimumScale = 0.65f;
    [SerializeField, Min(0.1f)] private float maximumScale = 1.35f;

    private Coroutine waves;

    private void OnEnable()
    {
        if (player != null && rockPrefab != null)
            waves = StartCoroutine(RunWaves());
        else
            Debug.LogWarning("RockAvalanche requiere Player y Rock Prefab.", this);
    }

    private void OnDisable()
    {
        if (waves != null)
            StopCoroutine(waves);
        waves = null;
    }

    private IEnumerator RunWaves()
    {
        var cooldown = new WaitForSeconds(timeBetweenAvalanches);
        while (true)
        {
            yield return cooldown;
            float end = Time.time + avalancheDuration;
            do
            {
                SpawnRock();
                float remaining = end - Time.time;
                if (remaining <= 0f)
                    break;
                yield return new WaitForSeconds(Mathf.Min(spawnInterval, remaining));
            } while (Time.time < end);
        }
    }

    private void SpawnRock()
    {
        if (player == null)
            return;

        Transform car = player.transform;
        Vector3 forward = Vector3.ProjectOnPlane(car.forward, Vector3.up).normalized;
        Vector3 across = Vector3.Cross(Vector3.up, forward);
        Vector3 ahead = car.position + forward * forwardDistance;
        if (route != null && route.TryGetAhead(car.position, forward, forwardDistance, out Vector3 roadPoint, out Vector3 roadAcross))
        {
            ahead = roadPoint;
            across = roadAcross;
        }
        float halfWidth = roadWidth * 0.5f;
        for (int attempt = 0; attempt < 5; attempt++)
        {
            Vector3 point = ahead + across * Random.Range(-halfWidth, halfWidth);
            if (!TryGetRoadHeight(point, out float roadHeight))
                continue;

            point.y = roadHeight + spawnHeight;
            Rigidbody rock = Instantiate(rockPrefab, point, Random.rotation);
            float scale = Random.Range(Mathf.Min(minimumScale, maximumScale),
                Mathf.Max(minimumScale, maximumScale));
            rock.transform.localScale *= scale;
            Destroy(rock.gameObject, rockLifetime);
            return;
        }
    }

    private bool TryGetRoadHeight(Vector3 point, out float height)
    {
        var ray = new Ray(point + Vector3.up * (spawnHeight + 12f), Vector3.down);
        float distance = spawnHeight + 30f;
        RaycastHit hit;
        bool found = roadSurface != null
            ? roadSurface.Raycast(ray, out hit, distance)
            : Physics.Raycast(ray, out hit, distance, roadMask, QueryTriggerInteraction.Ignore);
        height = hit.point.y;
        return found;
    }
}
