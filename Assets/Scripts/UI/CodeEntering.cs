using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class CodeEntering : MonoBehaviour
{
    [SerializeField]private int[] codesValue;
    [SerializeField]private int[] correctCode;
    [SerializeField]private GameObject[] scrll;
    [SerializeField] private GameObject key;
    private int dX = 0;
    public void SetCorrectCode(int index, int value)
    {
        if (index < 0 || value < 0)
        {
            Debug.LogError($"CodeEntering: invalid code index/value ({index}, {value}).", this);
            return;
        }

        if (correctCode == null)
            correctCode = new int[index + 1];
        else if (index >= correctCode.Length)
        {
            int[] resizedCode = new int[index + 1];
            System.Array.Copy(correctCode, resizedCode, correctCode.Length);
            correctCode = resizedCode;
        }

        correctCode[index] = value;
    }

    public int CorrectCodeLength => correctCode == null ? 0 : correctCode.Length;
    public void EnterValue(int _dX)
    {
        dX = _dX;
    }
    public void Scroll(int i)
    {
        if (codesValue[i]+dX < 0 || codesValue[i] + dX > 10)
        {
            Debug.Log("Index out of bounds");
            return;
        }
        codesValue[i] += dX;
        scrll[i].transform.position+= new Vector3(0, -dX * 78, 0);
    }
    public void EnterCode()
    {
        if (CheckCode())
        {
            Debug.Log("Correct code");
            key.GetComponent<Key>().IUse();
        }
    }
    public void Close()
    {
        Cursor.lockState = CursorLockMode.Locked; Cursor.visible = true;
    }
    public bool CheckCode()
    {
        for (int i = 0; i < codesValue.Length; i++)
        {
            if (codesValue[i] != correctCode[i])
            {
                Debug.Log("Incorrect code");
                return false;
            }
        }
        return true;
    }
}
