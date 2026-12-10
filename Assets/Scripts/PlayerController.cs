using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class PlayerController : MonoBehaviour
{
    [Header("Motor")]
    [SerializeField, Min(0f)] private float forwardSpeed = 14f;
    [SerializeField, Min(0f)] private float reverseSpeed = 6f;
    [SerializeField, Min(0f)] private float acceleration = 12f;
    [SerializeField, Min(0f)] private float braking = 36f;
    [SerializeField, Min(0f)] private float coastingDeceleration = 5f;

    [Header("Dirección y estabilidad")]
    [SerializeField, Min(0f)] private float steeringSpeed = 75f;
    [SerializeField, Min(0.01f)] private float fullSteeringSpeed = 4f;
    [SerializeField, Min(0f)] private float steeringResponse = 6f;
    [SerializeField, Min(0f)] private float lateralGrip = 8f;
    [SerializeField, Min(0f)] private float centerOfMassDrop = 0.45f;

    [Header("Apoyo sobre el suelo")]
    [SerializeField, Min(0f)] private float downforcePerSpeed = 0.65f;
    [SerializeField, Min(0f)] private float maxDownforce = 14f;
    private readonly RaycastHit[] groundHits = new RaycastHit[12];
    private float throttle;
    private float steeringTarget;
    private bool brake;
    private bool pointerAccelerate;
    private bool pointerBrake;

    [Header("Daño")]
    [SerializeField, Min(1)] private int maximumHealth = 100;
    [SerializeField, Min(0)] private int rockDamage = 18;
    [SerializeField, Min(0)] private int obstacleDamage = 25;
    [SerializeField, Min(0f)] private float minimumDamageSpeed = 1.2f;

    public int Health { get; private set; }
    public int MaximumHealth => maximumHealth;
    public bool Accelerating => throttle > 0f;
    public bool Braking => brake;
    public void SetAccelerator(bool pressed) => pointerAccelerate = pressed;
    public void SetBrake(bool pressed) => pointerBrake = pressed;

    public Rigidbody Body { get; private set; }
    public float HorizontalInput { get; private set; }
    public float SpeedKmh => Body != null ? Body.linearVelocity.magnitude * 3.6f : 0f;

    private void Awake()
    {
        if (!TryGetComponent(out Rigidbody body))
            body = gameObject.AddComponent<Rigidbody>();

        Body = body;
        Health = maximumHealth;
        Body.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        Body.interpolation = RigidbodyInterpolation.Interpolate;
        Body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        Body.ResetCenterOfMass();
        Body.centerOfMass -= Vector3.up * centerOfMassDrop;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(gameObject.scene.name);
            return;
        }

        throttle = Axis(pointerAccelerate || (keyboard != null &&
            (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)),
            keyboard != null && (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed));
        steeringTarget = keyboard == null ? 0f : Axis(
            keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed,
            keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed);
        brake = pointerBrake || (keyboard != null && keyboard.spaceKey.isPressed);
        if (Health == 0)
        {
            throttle = 0f;
            steeringTarget = 0f;
            brake = true;
        }
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        HorizontalInput = Mathf.MoveTowards(HorizontalInput, steeringTarget, steeringResponse * dt);

        Vector3 planarVelocity = Vector3.ProjectOnPlane(Body.linearVelocity, Vector3.up);
        if (!IsNearRoad())
            return;

        Body.AddForce(Vector3.down * Mathf.Min(maxDownforce, downforcePerSpeed * planarVelocity.magnitude),
            ForceMode.Acceleration);
        Vector3 forward = Body.rotation * Vector3.forward;
        float longitudinalSpeed = Vector3.Dot(planarVelocity, forward);
        float turningFactor = Mathf.Clamp(longitudinalSpeed / fullSteeringSpeed, -1f, 1f);
        if (Mathf.Abs(longitudinalSpeed) > 0.15f && Mathf.Abs(HorizontalInput) > 0.01f)
        {
            float yaw = HorizontalInput * steeringSpeed * turningFactor * dt;
            Body.MoveRotation(Quaternion.AngleAxis(yaw, Vector3.up) * Body.rotation);
        }

        float targetSpeed = brake ? 0f : throttle * (throttle < 0f ? reverseSpeed : forwardSpeed);
        bool changingDirection = throttle * longitudinalSpeed < 0f;
        float rate = brake || changingDirection ? braking
            : Mathf.Approximately(throttle, 0f) ? coastingDeceleration : acceleration;
        float nextSpeed = Mathf.MoveTowards(longitudinalSpeed, targetSpeed, rate * dt);
        Vector3 lateralVelocity = planarVelocity - forward * longitudinalSpeed;
        float grip = 1f - Mathf.Exp(-lateralGrip * dt);
        Body.AddForce(forward * (nextSpeed - longitudinalSpeed) - lateralVelocity * grip,
            ForceMode.VelocityChange);
    }

    private bool IsNearRoad()
    {
        int count = Physics.RaycastNonAlloc(Body.position + Vector3.up * .55f, Vector3.down,
            groundHits, 1.08f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            Collider hit = groundHits[i].collider;
            if (hit is TerrainCollider || hit.TryGetComponent(out RaceRoute _))
                return true;
        }
        return false;
    }

    public void ApplyRockImpact(float speedLoss)
    {
        Vector3 velocity = Body.linearVelocity;
        Vector3 planar = Vector3.ProjectOnPlane(velocity, Vector3.up);
        Body.linearVelocity = velocity - planar * Mathf.Clamp01(speedLoss);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (Health == 0 || collision.relativeVelocity.sqrMagnitude < minimumDamageSpeed * minimumDamageSpeed)
            return;

        var rock = collision.collider.GetComponentInParent<RockObstacle>();
        if (rock != null && rock.TryConsumeDamage())
            Health = Mathf.Max(0, Health - rockDamage);
        else if (collision.collider.GetComponentInParent<DamageObstacle>() is DamageObstacle obstacle && obstacle.TryRegisterHit())
            Health = Mathf.Max(0, Health - obstacleDamage);
    }

    private static float Axis(bool positive, bool negative)
    {
        return (positive ? 1f : 0f) - (negative ? 1f : 0f);
    }
}
