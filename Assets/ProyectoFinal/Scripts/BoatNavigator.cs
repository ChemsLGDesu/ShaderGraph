using UnityEngine;

/// <summary>
/// Navegación automática y suave para el JetBoat.
/// Sigue una ruta cerrada (elipse configurable o waypoints) y añade
/// flotabilidad visual sutil alrededor del nivel del agua.
/// </summary>
[DisallowMultipleComponent]
public class BoatNavigator : MonoBehaviour
{
    [Header("Ruta")]
    [Tooltip("Velocidad de avance en unidades/segundo.")]
    public float moveSpeed = 4.5f;

    [Tooltip("Puntos de ruta cerrados. Si está vacío se genera una elipse.")]
    public Vector3[] waypoints = new Vector3[0];

    [Tooltip("Genera automáticamente una ruta elíptica si no hay waypoints.")]
    public bool useEllipse = true;
    public Vector3 ellipseCenter = new Vector3(-35f, 0f, -145f);
    public float ellipseRadiusX = 20f;
    public float ellipseRadiusZ = 14f;
    public int ellipseSegments = 16;

    [Header("Suavizado")]
    [Tooltip("Velocidad de giro hacia la dirección de avance.")]
    public float turnSmoothness = 2.2f;
    public float arrivalDistance = 1.5f;
    public bool snapToFirstWaypointOnStart = false;

    [Header("Flotabilidad visual")]
    public float waterLevel = 0f;
    [Tooltip("Amplitud del bob vertical (olas pequeñas).")]
    public float waveAmplitude = 0.09f;
    public float waveFrequency = 1.1f;
    [Tooltip("Cabeceo sutil en grados.")]
    public float pitchAmplitude = 1.0f;
    public float pitchFrequency = 0.9f;
    [Tooltip("Balanceo sutil en grados.")]
    public float rollAmplitude = 2.0f;
    public float rollFrequency = 0.7f;

    int currentIndex;
    Quaternion yawRotation;
    float phase;

    void Awake()
    {
        if (waypoints == null || waypoints.Length < 2)
        {
            if (useEllipse) BuildEllipseWaypoints();
        }

        if (TryGetComponent(out Rigidbody rb))
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        yawRotation = transform.rotation;
        phase = Random.value * Mathf.PI * 2f;
    }

    void Start()
    {
        if (snapToFirstWaypointOnStart && waypoints.Length > 0)
        {
            Vector3 p = waypoints[0];
            transform.position = new Vector3(p.x, waterLevel, p.z);
        }
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length < 2) return;

        Vector3 pos = transform.position;
        Vector3 flatPos = new Vector3(pos.x, waterLevel, pos.z);
        Vector3 target = waypoints[currentIndex];
        Vector3 flatTarget = new Vector3(target.x, waterLevel, target.z);

        Vector3 toTarget = flatTarget - flatPos;
        toTarget.y = 0f;

        if (toTarget.sqrMagnitude <= arrivalDistance * arrivalDistance)
        {
            currentIndex = (currentIndex + 1) % waypoints.Length;
            target = waypoints[currentIndex];
            flatTarget = new Vector3(target.x, waterLevel, target.z);
            toTarget = flatTarget - flatPos;
            toTarget.y = 0f;
        }

        // Se sigue el segmento recto del waypoint para no cortar esquinas
        // y mantener el barco siempre sobre agua despejada.
        Vector3 nextFlat = Vector3.MoveTowards(flatPos, flatTarget, moveSpeed * Time.deltaTime);

        Vector3 lookDirection = flatTarget - nextFlat;
        lookDirection.y = 0f;
        if (lookDirection.sqrMagnitude > 0.0001f)
        {
            Quaternion desired = Quaternion.LookRotation(lookDirection.normalized, Vector3.up);
            yawRotation = Quaternion.Slerp(yawRotation, desired,
                1f - Mathf.Exp(-turnSmoothness * Time.deltaTime));
        }

        float bob = Mathf.Sin(Time.time * waveFrequency + phase) * waveAmplitude;
        float pitch = Mathf.Sin(Time.time * pitchFrequency + phase * 1.7f) * pitchAmplitude;
        float roll = Mathf.Cos(Time.time * rollFrequency + phase * 0.6f) * rollAmplitude;

        transform.position = new Vector3(nextFlat.x, waterLevel + bob, nextFlat.z);
        transform.rotation = yawRotation * Quaternion.Euler(pitch, 0f, roll);
    }

    void BuildEllipseWaypoints()
    {
        int segments = Mathf.Max(4, ellipseSegments);
        waypoints = new Vector3[segments];
        for (int i = 0; i < segments; i++)
        {
            float angle = (i / (float)segments) * Mathf.PI * 2f;
            waypoints[i] = new Vector3(
                ellipseCenter.x + Mathf.Cos(angle) * ellipseRadiusX,
                ellipseCenter.y,
                ellipseCenter.z + Mathf.Sin(angle) * ellipseRadiusZ);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (waypoints == null || waypoints.Length < 2) return;
        Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.8f);
        for (int i = 0; i < waypoints.Length; i++)
        {
            Vector3 a = waypoints[i];
            Vector3 b = waypoints[(i + 1) % waypoints.Length];
            Gizmos.DrawLine(a, b);
            Gizmos.DrawSphere(a, 0.6f);
        }
    }
}
