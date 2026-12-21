using System.Collections;
using TMPro;
using UnityEngine;

public class PooledFloatingText : MonoBehaviour
{
    private FTPool pool;
    private TMP_Text textComponent;
    private Coroutine lifetimeCoroutine;

    private void Awake()
    {
        textComponent = GetComponentInChildren<TMP_Text>(true);
    }

    public void Play(FTPool targetPool, string text, float lifetime, float riseSpeed)
    {
        pool = targetPool;
        if (textComponent == null)
        {
            textComponent = GetComponentInChildren<TMP_Text>(true);
        }
        if (textComponent != null && text != null)
        {
            textComponent.text = text;
        }
        if (textComponent != null)
        {
            Color color = textComponent.color;
            color.a = 1f;
            textComponent.color = color;
        }

        if (lifetimeCoroutine != null)
        {
            StopCoroutine(lifetimeCoroutine);
        }
        lifetimeCoroutine = StartCoroutine(Run(lifetime, riseSpeed));
    }

    private IEnumerator Run(float lifetime, float riseSpeed)
    {
        float elapsed = 0f;
        lifetime = Mathf.Max(0.1f, lifetime);
        Color? initialColor = textComponent != null ? textComponent.color : (Color?)null;

        while (elapsed < lifetime)
        {
            elapsed += Time.deltaTime;
            transform.position += Vector3.up * riseSpeed * Time.deltaTime;

            if (textComponent != null)
            {
                Color color = textComponent.color;
                color.a = initialColor.HasValue
                    ? Mathf.Lerp(initialColor.Value.a, 0f, elapsed / lifetime)
                    : 1f;
                textComponent.color = color;
            }
            yield return null;
        }

        if (pool != null)
        {
            pool.GiveBackToPool(gameObject);
        }
        lifetimeCoroutine = null;
    }

    public void ResetForPool()
    {
        if (lifetimeCoroutine != null)
        {
            StopCoroutine(lifetimeCoroutine);
            lifetimeCoroutine = null;
        }
    }

    private void OnDisable()
    {
        ResetForPool();
    }
}
