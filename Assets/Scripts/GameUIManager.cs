using UnityEngine;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance { get; private set; }

    [Header("Mensajes")]
    [SerializeField] private GameObject loseText;
    [SerializeField] private GameObject winText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (loseText != null) loseText.SetActive(false);
        if (winText != null) winText.SetActive(false);
    }

    public void ShowLose()
    {
        if (loseText != null) loseText.SetActive(true);
    }

    public void ShowWin()
    {
        if (winText != null) winText.SetActive(true);
    }
}

