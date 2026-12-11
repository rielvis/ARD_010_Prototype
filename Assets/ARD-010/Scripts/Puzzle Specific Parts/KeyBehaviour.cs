using UnityEngine;

public class KeyBehaviour : MonoBehaviour
{
    public GameObject keypadCodeHint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Codebox")
        {
            keypadCodeHint.SetActive(true);
            gameObject.SetActive(false);
        }
    }
}
