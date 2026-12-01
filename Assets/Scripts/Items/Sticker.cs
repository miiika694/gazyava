using UnityEngine;

public class Sticker : MonoBehaviour, IInteractable
{
    public string _type { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
    [SerializeField] private int indx;
    private bool state;
    public void IUse()
    {
        if (!state)
        {
            GameManager.Instance.sticker.SetActive(true);
            GameManager.Instance.sticker.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = (GameManager.Instance.stickerTexts.text.Split("\n")[indx]);
            state = true;
        }
        else
        {
            IEndUse();
        }
    }
    public void IEndUse()
    {
        state = false;
        GameManager.Instance.sticker.SetActive(false);
    }
}
