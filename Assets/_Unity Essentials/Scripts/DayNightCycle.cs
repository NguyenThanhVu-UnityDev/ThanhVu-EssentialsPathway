using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Tooltip("Duration of one full day (360° rotation) in seconds.")]
    public float secondsPerDay = 120f;

    [Tooltip("Start offset of the day as a normalized value [0,1]. 0 = 0°, 0.5 = 180°")]
    [Range(0f, 1f)]
    public float startNormalizedTime = 0f;

    // internal normalized time [0,1)
    [SerializeField, HideInInspector]
    private float normalizedTime;

    void OnEnable()
    {
        normalizedTime = Mathf.Repeat(startNormalizedTime, 1f);
    }

    void Update()
    {
        if (secondsPerDay <= 0f)
            return; // guard against div by zero or invalid config

        normalizedTime = Mathf.Repeat(normalizedTime + Time.deltaTime / secondsPerDay, 1f);

        // Map normalized time [0,1) to 0..360 degrees and apply to local X rotation.
        float angle = normalizedTime * 360f;
        transform.localRotation = Quaternion.Euler(angle, transform.localRotation.y, transform.localRotation.z);
        //transform.localEulerAngles = e;
    }
}