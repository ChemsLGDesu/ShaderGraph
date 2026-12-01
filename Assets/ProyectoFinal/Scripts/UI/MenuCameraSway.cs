using UnityEngine;

/// <summary>
/// Movimiento orbital/respiración muy sutil para la cámara del menú principal.
/// </summary>
public class MenuCameraSway : MonoBehaviour
{
    public float amplitude = 0.35f;
    public float speed = 0.25f;

    Vector3 basePosition;
    Quaternion baseRotation;

    void Awake()
    {
        CaptureBase();
    }

    void OnEnable()
    {
        CaptureBase();
    }

    void CaptureBase()
    {
        basePosition = transform.position;
        baseRotation = transform.rotation;
    }

    void Update()
    {
        float t = Time.time * speed;

        Vector3 offset = baseRotation * new Vector3(
            Mathf.Sin(t) * amplitude,
            Mathf.Sin(t * 0.7f + 1.1f) * amplitude * 0.22f,
            Mathf.Cos(t * 0.85f) * amplitude * 0.65f);

        Quaternion rotationOffset = Quaternion.Euler(
            Mathf.Sin(t * 0.6f) * 0.35f,
            Mathf.Cos(t * 0.8f) * 0.25f,
            0.0f);

        transform.SetPositionAndRotation(basePosition + offset, baseRotation * rotationOffset);
    }
}
