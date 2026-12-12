using UnityEngine;
using UnityEngine.InputSystem;

public class Codebox : MonoBehaviour
{
    public GameObject keypadCodeHint;

    [Header("Managers")]
    public InventoryManager inventoryManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        keypadCodeHint.SetActive(false);
        inventoryManager = GameObject.Find("InventoryManager").GetComponent<InventoryManager>();
    }

    // Update is called once per frame
    void Update()
    {
        CodeboxUnlockDetection();
    }

    void CodeboxUnlockDetection()
    {
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

        Vector2 screenPosition = Pointer.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            Debug.Log($"Hit: {hit.collider.gameObject.name}");
            if (hit.collider.name == "Codebox" && inventoryManager.heldItem.name == "Key")
            {
                keypadCodeHint.SetActive(true);
            }
        }
    }
}
