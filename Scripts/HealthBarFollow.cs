// Assets/Scripts/HealthBarFollow.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Canvas))]
public class HealthBarFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 1.5f, 0);
    public Image fillImage;
    public TextMeshProUGUI label;
    public Gradient healthGradient;
    public float smoothTime = 0.1f;

    private Canvas canvas;
    private Camera cam;
    private RectTransform rect;
    private Vector3 velocity;

    private void Awake()
    {
        canvas = GetComponent<Canvas>();
        cam = Camera.main;
        rect = GetComponent<RectTransform>();

        canvas.renderMode = RenderMode.WorldSpace;
        rect.sizeDelta = new Vector2(100, 20);

        // FORCE OPAQUE + SHARP
        var images = GetComponentsInChildren<Image>();
        foreach (var img in images)
        {
            img.type = Image.Type.Simple;
            img.color = new Color(img.color.r, img.color.g, img.color.b, 1f);
        }

        // FORCE FILL COLOR = #15FF00
        if (fillImage != null)
            fillImage.color = new Color32(21, 255, 0, 255); // #15FF00
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 worldPos = target.position + offset;
        Vector3 screenPos = cam.WorldToScreenPoint(worldPos);
        rect.position = Vector3.SmoothDamp(rect.position, screenPos, ref velocity, smoothTime);
    }

    public void UpdateHealth(int current, int max)
    {
        float fill = (float)current / max;
        fillImage.fillAmount = Mathf.Lerp(fillImage.fillAmount, fill, Time.deltaTime * 10f);
        label.text = $"{current}/{max}";

        // KEEP #15FF00 (ignore gradient)
        fillImage.color = new Color32(21, 255, 0, 255); // #15FF00
    }
}