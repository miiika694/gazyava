using UnityEngine;

public class GameManager : MonoBehaviour
{
    public TextAsset stickerTexts;
    public GameObject sticker;
    public static GameManager Instance;
    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
