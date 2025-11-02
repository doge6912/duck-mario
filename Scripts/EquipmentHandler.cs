using UnityEngine;

public class EquipmentHandler : MonoBehaviour
{
    [System.Serializable]
    public class EquipmentPoint
    {
        public string name;
        public Transform attachPoint;
        public GameObject equippedItem;
        public Vector3 originalScale;
        public Vector3 offset;
        public bool shouldFlip = true;
    }

    [Header("Equipment Points")]
    [SerializeField] private EquipmentPoint[] equipmentPoints;

    private DuckMovement duckMovement;

    private void Awake()
    {
        duckMovement = GetComponent<DuckMovement>();

        foreach (var p in equipmentPoints)
        {
            if (p.equippedItem != null)
            {
                p.originalScale = p.equippedItem.transform.localScale;
            }
        }
    }

    private void LateUpdate()
    {
        if (duckMovement == null) return;

        bool facingRight = duckMovement.IsFacingRight();

        foreach (var p in equipmentPoints)
        {
            // CORRECT: Check fields, not the struct
            if (p.equippedItem == null || !p.shouldFlip) continue;

            // Flip scale
            Vector3 scale = p.originalScale;
            scale.x = facingRight ? p.originalScale.x : -p.originalScale.x;
            p.equippedItem.transform.localScale = scale;

            // Update position with offset
            Vector3 pos = p.attachPoint.position;
            pos += facingRight ? p.offset : new Vector3(-p.offset.x, p.offset.y, p.offset.z);
            p.equippedItem.transform.position = pos;
        }
    }

    /// <summary>
    /// Equip an item to a named point (instantiates prefab)
    /// </summary>
    public void Equip(string pointName, GameObject itemPrefab)
    {
        var point = System.Array.Find(equipmentPoints, p => p.name == pointName);
        if (point == null)
        {
            Debug.LogWarning($"[EquipmentHandler] No point named '{pointName}' found.");
            return;
        }

        // Remove old
        if (point.equippedItem != null)
            Destroy(point.equippedItem);

        // Instantiate and parent
        point.equippedItem = Instantiate(itemPrefab, point.attachPoint);
        point.equippedItem.transform.localPosition = point.offset;
        point.originalScale = point.equippedItem.transform.localScale;
    }

    /// <summary>
    /// Remove equipped item
    /// </summary>
    public void Unequip(string pointName)
    {
        var point = System.Array.Find(equipmentPoints, p => p.name == pointName);
        if (point?.equippedItem != null)
        {
            Destroy(point.equippedItem);
            point.equippedItem = null;
        }
    }
}