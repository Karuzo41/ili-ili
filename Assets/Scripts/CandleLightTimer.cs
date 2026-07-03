using System.Collections;
using UnityEngine;

public class CandleLightTimer : MonoBehaviour
{
    [Header("Light Target (assign one)")]
    [Tooltip("Direct Light component to toggle. If set, this is used.")]
    public Light candleLight;
    [Tooltip("Alternative: the GameObject that contains the light (will toggle active state).")]
    public GameObject candleLightObject;
    [Tooltip("The flame GameObject (particle system or sprite) to toggle when the light is off/on).")]
    public GameObject candleFlame;

    [Header("Timing (seconds)")]
    [SerializeField] float interval = 30f; // time between turning off
    [SerializeField] float offDuration = 10f; // time light stays off

    void Start()
    {
        // sanitize values
        if (interval < 0f) interval = 0f;
        if (offDuration < 0f) offDuration = 0f;

        StartCoroutine(CycleRoutine());
    }

    IEnumerator CycleRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);
            SetLightEnabled(false);
            yield return new WaitForSeconds(offDuration);
            SetLightEnabled(true);
        }
    }

    void SetLightEnabled(bool enabled)
    {
        if (candleLight != null)
        {
            candleLight.enabled = enabled;
        }
        else if (candleLightObject != null)
        {
            candleLightObject.SetActive(enabled);
        }

        if (candleFlame != null)
        {
            candleFlame.SetActive(enabled);
        }
    }

    void OnDisable()
    {
        // ensure light is left on when script disabled
        SetLightEnabled(true);
    }
}
