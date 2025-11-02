using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class PowerupManager : MonoBehaviour
{
    [System.Serializable]
    public class ActivePowerup
    {
        public string name;          // e.g. "Speed Boost"
        public float duration;       // Remaining time
        public Sprite icon;          // UI icon
        public Color color;          // Tint or glow
    }

    [Header("UI")]
    public Transform powerupPanel;   // Parent for icons (e.g. Canvas > PowerupPanel)
    public GameObject powerupIconPrefab; // Prefab: Image + Text

    [Header("Settings")]
    public float iconSize = 50f;

    private List<ActivePowerup> activePowerups = new List<ActivePowerup>();
    private Dictionary<string, Coroutine> timers = new Dictionary<string, Coroutine>();
    private DuckMovement duck;
    private DuckGameManager gm;

    private void Awake()
    {
        duck = GetComponent<DuckMovement>();
        gm = FindObjectOfType<DuckGameManager>();
    }

    private void Start()
    {
        if (powerupPanel == null)
            Debug.LogWarning("[PowerupManager] Assign a UI panel for icons!");
    }

    /// <summary>
    /// Add a powerup (call from Collectible or Mystery Block)
    /// </summary>
    public void AddPowerup(string name, float duration, Sprite icon, Color color)
    {
        // Stack or refresh?
        var existing = activePowerups.Find(p => p.name == name);
        if (existing != null)
        {
            existing.duration = duration; // Refresh timer
            if (timers.ContainsKey(name)) StopCoroutine(timers[name]);
        }
        else
        {
            var pu = new ActivePowerup { name = name, duration = duration, icon = icon, color = color };
            activePowerups.Add(pu);
            CreateIcon(pu);
        }

        // Start timer
        if (timers.ContainsKey(name)) timers[name] = StartCoroutine(PowerupTimer(name, duration));
        else timers.Add(name, StartCoroutine(PowerupTimer(name, duration)));

        // Apply effect immediately
        ApplyEffect(name, true);
    }

    private IEnumerator PowerupTimer(string name, float duration)
    {
        float timeLeft = duration;
        var pu = activePowerups.Find(p => p.name == name);

        while (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            pu.duration = timeLeft;
            UpdateIcon(pu);
            yield return null;
        }

        // Expire
        RemovePowerup(name);
    }

    private void RemovePowerup(string name)
    {
        var pu = activePowerups.Find(p => p.name == name);
        if (pu != null)
        {
            activePowerups.Remove(pu);
            ApplyEffect(name, false);
            DestroyIcon(pu);
        }

        if (timers.ContainsKey(name))
        {
            if (timers[name] != null) StopCoroutine(timers[name]);
            timers.Remove(name);
        }
    }

    private void ApplyEffect(string name, bool activate)
    {
        switch (name)
        {
            case "Speed Boost":
                duck.moveSpeed = activate ? duck.moveSpeed * 1.5f : duck.moveSpeed / 1.5f;
                break;
            case "Jump Boost":
                duck.jumpVelocity = activate ? duck.jumpVelocity * 1.4f : duck.jumpVelocity / 1.4f;
                break;
            case "Shield":
                gm.ActivateShield();
                break;
            // Add more: "Fire Flower", "Big Duck", etc.
        }
    }

    // ------------------- UI ICONS -------------------
    private void CreateIcon(ActivePowerup pu)
    {
        if (powerupIconPrefab == null || powerupPanel == null) return;

        GameObject iconObj = Instantiate(powerupIconPrefab, powerupPanel);
        var img = iconObj.GetComponent<Image>();
        var text = iconObj.GetComponentInChildren<Text>();

        if (img) { img.sprite = pu.icon; img.color = pu.color; }
        if (text) text.text = Mathf.CeilToInt(pu.duration).ToString();

        iconObj.name = pu.name;
        iconObj.GetComponent<RectTransform>().sizeDelta = new Vector2(iconSize, iconSize);
    }

    private void UpdateIcon(ActivePowerup pu)
    {
        if (powerupPanel == null) return;
        var iconObj = powerupPanel.Find(pu.name);
        if (iconObj)
        {
            var text = iconObj.GetComponentInChildren<Text>();
            if (text) text.text = Mathf.CeilToInt(pu.duration).ToString();
        }
    }

    private void DestroyIcon(ActivePowerup pu)
    {
        if (powerupPanel == null) return;
        var iconObj = powerupPanel.Find(pu.name);
        if (iconObj) Destroy(iconObj.gameObject);
    }

    // Optional: Get active list
    public List<ActivePowerup> GetActivePowerups() => activePowerups;
}