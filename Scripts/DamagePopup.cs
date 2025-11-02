using UnityEngine;
using TMPro;
using System.Collections;

public class DamagePopup : MonoBehaviour
{
    public float floatSpeed = 2f;
    public float fadeDuration = 0.8f;
    public float scaleDuration = 0.3f;

    private TextMeshProUGUI text;
    private CanvasGroup canvasGroup;
    private Vector3 startScale;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
        canvasGroup = GetComponent<CanvasGroup>();
        startScale = transform.localScale;
    }

    public void Setup(int damage, Color color)
    {
        text.text = $"-{damage}";
        text.color = color;
        StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        // Scale up
        float t = 0;
        while (t < scaleDuration)
        {
            t += Time.deltaTime;
            float scale = Mathf.Lerp(0.5f, 1.2f, t / scaleDuration);
            transform.localScale = startScale * scale;
            yield return null;
        }

        // Float up + fade
        t = 0;
        Vector3 startPos = transform.position;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            canvasGroup.alpha = alpha;
            transform.position = startPos + Vector3.up * floatSpeed * t;
            yield return null;
        }

        Destroy(gameObject);
    }
}