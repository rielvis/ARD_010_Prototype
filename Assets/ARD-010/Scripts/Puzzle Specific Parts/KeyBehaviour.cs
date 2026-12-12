using UnityEngine;

public class KeyBehaviour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Codebox")
        {
            other.gameObject.GetComponent<Codebox>().keypadCodeHint.SetActive(true);
            gameObject.SetActive(false);
            GameObject.Find("XRManager").GetComponent<XRManager>().DropObject();
        }
    }
}
