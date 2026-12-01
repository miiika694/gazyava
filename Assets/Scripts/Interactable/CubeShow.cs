using UnityEngine;

public class CubeShow : PickableItems, IItem
{
    public string _type { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public string id { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public float firstFloat { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    public float secondFloat { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

    public override void PickUp()
    {
        base.PickUp();
        GetComponent<MeshRenderer>().material.color = Color.green;
    }
}
