// Assets/Scripts/HealthBarUI.cs
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class HealthBarUI : MonoBehaviour
{
    private void Awake()
    {
        var img = GetComponent<Image>();
        img.type = Image.Type.Simple;
        img.pixelsPerUnitMultiplier = 1f;
    }
}