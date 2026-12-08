using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public sealed class VehicleController : MonoBehaviour
{
    [SerializeField, Min(0f)] private float forwardSpeed = 14f;
    [SerializeField, Min(0f)] private float reverseSpeed = 6f;
    [SerializeField, Min(0f)] private float acceleration = 12f;
    [SerializeField, Min(0f)] private float steeringSpeed = 75f;

    private Rigidbody body;
    private Transform followCamera;
    private Vector3 cameraOffset;
    private Quaternion cameraRotation;
    private Quaternion startRotation;
    private float throttle;
    private float steering;
    private bool brake;

    private void Awake()
    {
        if (!TryGetComponent(out body))
            body = gameObject.AddComponent<Rigidbody>();

        body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        startRotation = transform.rotation;

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            followCamera = mainCamera.transform;
            cameraOffset = followCamera.position - transform.position;
            cameraRotation = followCamera.rotation;
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        throttle = 0f;
        steering = 0f;
        brake = false;
        if (keyboard == null)
            return;

        throttle = (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1f : 0f)
            - (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1f : 0f);
        steering = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1f : 0f)
            - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1f : 0f);
        brake = keyboard.spaceKey.isPressed;
    }

    private void FixedUpdate()
    {
        Vector3 velocity = body.linearVelocity;
        float currentSpeed = Vector3.Dot(velocity, body.rotation * Vector3.forward);
        float targetSpeed = brake ? 0f : throttle * (throttle < 0f ? reverseSpeed : forwardSpeed);
        float rate = brake ? acceleration * 3f : acceleration;
        float speed = Mathf.MoveTowards(currentSpeed, targetSpeed, rate * Time.fixedDeltaTime);

        float steeringFactor = Mathf.Clamp(speed / 4f, -1f, 1f);
        float yaw = steering * steeringSpeed * steeringFactor * Time.fixedDeltaTime;
        Quaternion direction = Quaternion.AngleAxis(yaw, Vector3.up) * body.rotation;
        body.MoveRotation(direction);
        body.linearVelocity = direction * Vector3.forward * speed + Vector3.up * velocity.y;
    }

    private void LateUpdate()
    {
        if (followCamera == null)
            return;

        Quaternion turn = transform.rotation * Quaternion.Inverse(startRotation);
        followCamera.SetPositionAndRotation(transform.position + turn * cameraOffset, turn * cameraRotation);
    }
}
