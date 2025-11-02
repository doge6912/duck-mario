using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class Collectible : MonoBehaviour
{
    [Header("Powerup Settings")]
    public GameObject shoePrefab;        // Your Nike sneaker
    public float duration = 10f;         // 10 seconds
    public float speedMultiplier = 1.6f; // +60% speed

    private bool collected = false;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Update()
    {
        if (!collected)
            transform.Rotate(Vector3.up, 60f * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (collected || !col.CompareTag("Player")) return;
        collected = true;

        var handler = col.GetComponent<EquipmentHandler>();
        var movement = col.GetComponent<DuckMovement>();

        // Equip shoe
        handler?.Equip("Foot", shoePrefab);

        // Apply speed boost for 10 seconds
        if (movement != null)
            StartCoroutine(SpeedBoostRoutine(movement, handler));

        Destroy(gameObject);
    }

    private IEnumerator SpeedBoostRoutine(DuckMovement duck, EquipmentHandler handler)
    {
        // Apply boost
        float originalSpeed = duck.moveSpeed;
        duck.moveSpeed *= speedMultiplier;

        // Wait 10 seconds
        float timer = 0f;
        while (timer < duration)
        {
            if (duck == null) yield break;
            timer += Time.deltaTime;
            yield return null;
        }

        // Revert
        if (duck != null)
            duck.moveSpeed = originalSpeed;

        // Remove shoe
        handler?.Unequip("Foot");
    }
}