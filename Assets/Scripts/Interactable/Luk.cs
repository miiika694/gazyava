using UnityEngine;

public class Luk : MonoBehaviour, IInteractable
{
    public string _type { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }

    public void IUse()
    {
        if (PlayerMovement.inst.currItem != null)
        {
            transform.parent.Rotate(90, 0, 0);
            Invoke("EndDelayed", 1.5f);
        }
    }
    public void EndDelayed()
    {
        FindAnyObjectByType<EndGame>().End();
    }
}
