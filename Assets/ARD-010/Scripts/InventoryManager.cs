using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    /// <summary>
    /// Keeps track of what items we have in our inventory
    /// Because it is a set number of items, I'll use booleans to track whether we have something or not.
    /// </summary>
    
    [Header("Held Items")]
    public GameObject heldItem = null;
    public bool isHoldingItem = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (heldItem != null)
        {
            isHoldingItem = true;
            heldItem.GetComponent<Collider>().isTrigger = true;
        } 
        else if (heldItem == null)
        {
            isHoldingItem = false;
        }
    }
}
