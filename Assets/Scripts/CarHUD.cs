using TMPro;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class CarHUD : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PlayerController player;
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private RectTransform steeringWheel;

    [Header("Volante")]
    [SerializeField, Range(0f, 180f)] private float maxSteeringAngle = 75f;
    [SerializeField, Min(0.01f)] private float wheelResponse = 12f;

    [Header("Integridad")]
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Image healthFill;
    private int displayedHealth = -1;
    private int displayedSpeed = -1;
    private float wheelAngle;

    private void LateUpdate()
    {
        if (player == null)
            return;

        int speed = Mathf.RoundToInt(player.SpeedKmh);
        if (speedText != null && speed != displayedSpeed)
        {
            speedText.SetText("{0:0} KM/H", speed);
            displayedSpeed = speed;
        }

        if (displayedHealth != player.Health)
        {
            displayedHealth = player.Health;
            float ratio = (float)player.Health / player.MaximumHealth;
            if (healthText != null)
                healthText.text = player.Health == 0 ? "AUTO AVERIADO · R PARA REINICIAR"
                    : $"VIDA  {player.Health}/{player.MaximumHealth}";
            if (healthFill != null)
            {
                healthFill.fillAmount = ratio;
                healthFill.color = Color.Lerp(new Color(0.95f, 0.26f, 0.21f),
                    new Color(0.28f, 0.85f, 0.51f), ratio);
            }
        }

        if (steeringWheel != null)
        {
            float targetAngle = -player.HorizontalInput * maxSteeringAngle;
            float blend = 1f - Mathf.Exp(-wheelResponse * Time.unscaledDeltaTime);
            wheelAngle = Mathf.Lerp(wheelAngle, targetAngle, blend);
            steeringWheel.localRotation = Quaternion.Euler(0f, 0f, wheelAngle);
        }
    }
}
