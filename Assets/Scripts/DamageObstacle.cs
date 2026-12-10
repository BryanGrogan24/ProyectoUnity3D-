using UnityEngine;

[DisallowMultipleComponent]
public sealed class DamageObstacle : MonoBehaviour
{
    private float lastHit = float.NegativeInfinity;

    public bool TryRegisterHit()
    {
        if (Time.fixedTime - lastHit < 0.45f)
            return false;

        lastHit = Time.fixedTime;
        return true;
    }
}
