using UnityEngine;

public class ObjectController : MonoBehaviour
{
    public bool canBeTouched;
    public bool canBePickedUp;
    public enum Sides {A, B};
    public Sides side;

    private void OnTriggerStay(Collider other)
    {
        if (other.name == "SideA")
        {
            side = Sides.A;
        }
        else if (other.name == "SideB")
        {
            side = Sides.B;
        }
    }
}
