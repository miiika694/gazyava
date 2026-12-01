using UnityEngine;

public class PickableItems : MonoBehaviour, IInteractable
{
    [SerializeField] private Vector3 holdPos;
    [SerializeField] private Vector3 holdRot;
    string _type { get; set; } = "Pickable";
    string IInteractable._type { get => _type; set => _type = value; }

    public void IUse()
    {
        Debug.Log("Picked up: " + gameObject.name);
        PickUp();
    }
    public virtual void PickUp()
    {
        GameObject prItem = PlayerMovement.inst.currItem != null ? ((PickableItems)PlayerMovement.inst.currItem).gameObject : null;
        if (prItem != null)
        {
            prItem.GetComponent<Rigidbody>().isKinematic = false;
            prItem.GetComponent<BoxCollider>().enabled = true;
            prItem.transform.parent = null;
        }
        PlayerMovement.inst.currItem = this;
        transform.parent = PlayerMovement.inst.playerCamera.transform;
        GetComponent<BoxCollider>().enabled = false;
        GetComponent<Rigidbody>().isKinematic = true;
        transform.localPosition= holdPos;
        transform.localRotation=Quaternion.Euler(holdRot);
    }
}
