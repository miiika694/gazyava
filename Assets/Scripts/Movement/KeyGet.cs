using System;
using UnityEngine;

public class KeyGer : MonoBehaviour
{
    public static KeyCode Talk;
    public static KeyCode goForw;
    public static KeyCode goBackw;
    private readonly Array codes = Enum.GetValues(typeof(KeyCode));
    public static KeyCode goLeft;
    public static KeyCode goRight;
    public static IAsyncResult r;
    public static KeyCode b;
    public KeyCode[] key;

    [Header("Movement keys")]
    [SerializeField] private KeyCode forwardKey = KeyCode.W;
    [SerializeField] private KeyCode backwardKey = KeyCode.S;
    [SerializeField] private KeyCode leftKey = KeyCode.A;
    [SerializeField] private KeyCode rightKey = KeyCode.D;

    public Action<Vector2> MovePressed;
    public Action<Vector2> MoveReleased;
    public Action[] Pres =
    {
         new Action(() => PlayerMovement.inst.lightner.GetComponent<Items>().IUse()),//rmb
         new Action(() => PlayerMovement.inst.gameObject.GetComponent<Interact>().InteractMethod()),//lmb
         new Action(()=> { })//esc
    };
    public Action[] PresUp =
    {
        new Action(() => {}),//rmb
         new Action(() => {}),//lmb
         new Action(()=> { })//esc
    };
    public static bool doInput;
    public void Update()
    {
        if (!doInput)
        {

        }

        var b = KeyCode.None;
        int c = -1;
        if (!doInput == true)
        {
            int keyboardActionsCount = key == null ? 0 : Mathf.Min(Pres.Length, key.Length);
            for (int i = 0; i < keyboardActionsCount; i++)
            {
                KeyCode keyC = key[i];
                if (Input.GetKeyDown(keyC))
                {
                    b = keyC; c = i; Pres[c].Invoke();
                }

            }

            InvokeMovementActionsOnKeyDown();
            InvokeMovementActionsOnKeyUp();
        }
    }

    private void InvokeMovementActionsOnKeyDown()
    {
        if (Input.GetKeyDown(forwardKey)) MovePressed?.Invoke(Vector2.up);
        if (Input.GetKeyDown(backwardKey)) MovePressed?.Invoke(Vector2.down);
        if (Input.GetKeyDown(leftKey)) MovePressed?.Invoke(Vector2.left);
        if (Input.GetKeyDown(rightKey)) MovePressed?.Invoke(Vector2.right);
    }

    private void InvokeMovementActionsOnKeyUp()
    {
        if (Input.GetKeyUp(forwardKey)) MoveReleased?.Invoke(Vector2.up);
        if (Input.GetKeyUp(backwardKey)) MoveReleased?.Invoke(Vector2.down);
        if (Input.GetKeyUp(leftKey)) MoveReleased?.Invoke(Vector2.left);
        if (Input.GetKeyUp(rightKey)) MoveReleased?.Invoke(Vector2.right);
    }
    public void OnGUI()
    {
        if (Event.current != null && (Event.current.type == EventType.KeyUp || Event.current.type == EventType.MouseUp) && !doInput == true)
        {
            var b = KeyCode.None;
            int c = -1;
            int actionsCount = key == null ? 0 : Mathf.Min(PresUp.Length, key.Length);
            for (int i = 0; i < actionsCount; i++)
            {
                if (i == 10 || i == 11)
                    continue;

                KeyCode keyC = key[i];
                if (Input.GetKeyUp(keyC))
                {
                    b = keyC; c = i;
                    break;
                }

            }
            if (c >= 0)
            {
                PresUp[c].Invoke();
            }

            c = -1;
            int heldActionsCount = key == null ? 0 : Mathf.Min(Pres.Length, key.Length);
            for (int i = 0; i < heldActionsCount; i++)
            {

                KeyCode keyC = key[i];
                if (Input.GetKey(keyC))
                {
                    b = keyC; c = i;
                    Pres[c].Invoke();
                }
            }
        }
    }
}
