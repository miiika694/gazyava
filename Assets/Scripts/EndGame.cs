using UnityEngine;
using UnityEngine.UI;

public class EndGame : MonoBehaviour
{
    [SerializeField] private GameObject endGameMenu;

    public void End()
    {
        Destroy(FindAnyObjectByType<EnemyBehaviour>().gameObject);
        KeyGer.doInput = true;
        endGameMenu.SetActive(true);
    }
}
