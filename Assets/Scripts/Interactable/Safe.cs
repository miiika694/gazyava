using UnityEngine;

public class Safe : MonoBehaviour, IInteractable, IItem
{
    private bool keyOpened;
    string _type { get; set; } = "Pickable";
    string IInteractable._type { get => _type; set => _type = value; }

    [Header("JSON item data")]
    [SerializeField] private string itemId;
    [SerializeField] private string itemName;
    [SerializeField] private float itemFirstFloat;
    [SerializeField] private float itemSecondFloat;

    string IItem.id { get => itemId; set => itemId = value; }
    string IItem.name { get => itemName; set => itemName = value; }
    float IItem.firstFloat { get => itemFirstFloat; set => itemFirstFloat = value; }
    float IItem.secondFloat { get => itemSecondFloat; set => itemSecondFloat = value; }

    [SerializeField] private GameObject codeUI;
    public void IUse()
    {

        Cursor.lockState = CursorLockMode.None;
        OpenSafe();
        Cursor.visible = true;
    }
    private void OpenSafe()
    {
        codeUI.SetActive(true);
    }
}
