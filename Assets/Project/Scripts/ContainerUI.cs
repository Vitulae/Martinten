using System.Collections.Generic;
using UnityEngine;

public class ContainerUI : MonoBehaviour
{
    [Header("Konfiguracja pojemnika")]
    [SerializeField] private int slotCount = 4;
    [SerializeField] private Transform slotsContainer;
    [SerializeField] private GameObject slotPrefab;

    private readonly List<GameObject> spawnedSlots = new List<GameObject>();

    private void Awake()
    {
        GenerateSlots();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!gameObject.scene.IsValid()) return;

        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this != null)
            {
                GenerateSlots();
            }
        };
    }
#endif

    [ContextMenu("Wygeneruj podgląd slotów")]
    public void GenerateSlots()
    {
        if (slotsContainer == null || slotPrefab == null) return;

        for (int i = slotsContainer.childCount - 1; i >= 0; i--)
        {
            GameObject child = slotsContainer.GetChild(i).gameObject;
            if (Application.isPlaying)
            {
                Destroy(child);
            }
            else
            {
                DestroyImmediate(child);
            }
        }

        spawnedSlots.Clear();

        int safeCount = Mathf.Max(0, slotCount);
        for (int i = 0; i < safeCount; i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, slotsContainer);
            newSlot.name = $"Slot_{i:00}";
            spawnedSlots.Add(newSlot);
        }
    }
}
