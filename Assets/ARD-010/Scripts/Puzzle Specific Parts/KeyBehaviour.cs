using UnityEngine;

public class KeyBehaviour : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Codebox")
        {
            other.gameObject.GetComponent<Codebox>().keypadCodeHint.SetActive(true);
            gameObject.SetActive(false);
            GameObject.Find("XRManager").GetComponent<XRManager>().ThrowObject();
        }
    }
}
