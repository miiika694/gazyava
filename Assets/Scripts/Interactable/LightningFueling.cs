using UnityEngine;

public class LightningFueling : MonoBehaviour,IInteractable
{
    public string _type { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

    public void IUse()
    {
        var lg = PlayerMovement.inst.lightner.GetComponent<Lightning>();
        lg.fuel=Lightning.maxFuel;
        lg.sldr.value = lg.fuel / Lightning.maxFuel;
    }
}
