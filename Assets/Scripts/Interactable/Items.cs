using UnityEngine;

public class Items : MonoBehaviour, IInteractable
{
    public bool _state;

    public string _type { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

    public void IUse()
    {
        _state = !_state;
        if (true)
        {
            Debug.Log("Item used: " + gameObject.name);
            Use();
        }
    }
    public virtual void Use()
    {

    }
    public virtual void IEndUse()
    {
        _state = false;
    }
}
