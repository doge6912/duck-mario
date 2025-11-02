using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas), typeof(CanvasScaler))]
public class UIScaleSetup : MonoBehaviour
{
    private void Awake()
    {
        var canvas = GetComponent<Canvas>();
        var scaler = GetComponent<CanvasScaler>();

        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera ??= Camera.main;

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        if (Camera.main && Camera.main.orthographic)
            canvas.planeDistance = Camera.main.orthographicSize * 0.1f;
    }

#if UNITY_EDITOR
    private void Reset() => Awake();
#endif
}