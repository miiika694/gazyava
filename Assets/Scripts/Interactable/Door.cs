using UnityEngine;

public class Door : MonoBehaviour,IInteractable
{
    public string _type { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    [SerializeField] private BoxCollider collider;
    public void IUse()
    {
        transform.parent.Rotate(0, 90, 0);
        collider.enabled = false;
    }
}
