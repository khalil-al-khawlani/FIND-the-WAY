using System.Collections;
using UnityEngine;

public class FlickerLight : MonoBehaviour
{
    [SerializeField] private Light targetLight;
    [SerializeField] private float minIntensity = 0.2f;
    [SerializeField] private float maxIntensity = 1.0f;
    [SerializeField] private float minDelay = 0.05f;
    [SerializeField] private float maxDelay = 0.2f;
    [SerializeField] private bool useRandomColor = false;
    [SerializeField] private Color flickerColor = Color.white;

    private float originalIntensity;
    private Color originalColor;
    private Coroutine flickerRoutine;

    private void Awake()
    {
        if (targetLight == null)
        {
            targetLight = GetComponent<Light>();
        }

        if (targetLight != null)
        {
            originalIntensity = targetLight.intensity;
            originalColor = targetLight.color;
        }
    }

    private void OnEnable()
    {
        if (targetLight != null && flickerRoutine == null)
        {
            flickerRoutine = StartCoroutine(FlickerLoop());
        }
    }

    private void OnDisable()
    {
        if (flickerRoutine != null)
        {
            StopCoroutine(flickerRoutine);
            flickerRoutine = null;
        }

        if (targetLight != null)
        {
            targetLight.intensity = originalIntensity;
            targetLight.color = originalColor;
        }
    }

    private IEnumerator FlickerLoop()
    {
        while (true)
        {
            if (targetLight != null)
            {
                targetLight.intensity = Random.Range(minIntensity, maxIntensity);

                if (useRandomColor)
                {
                    targetLight.color = flickerColor;
                }
            }

            yield return new WaitForSeconds(Random.Range(minDelay, maxDelay));
        }
    }
}