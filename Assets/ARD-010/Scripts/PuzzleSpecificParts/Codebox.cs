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
}
