using UnityEngine;

public class Key : PickableItems
{
    [SerializeField] private GameObject keyOpener;
    public override void PickUp()
    {
        base.PickUp();
        Debug.Log("Picked up key: " + gameObject.name);
    }
}
