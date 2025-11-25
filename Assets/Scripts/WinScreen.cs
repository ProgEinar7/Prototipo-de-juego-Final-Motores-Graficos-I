using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class WinScreen : MonoBehaviour
{
    [SerializeField] private float delayToMenu = 5f;

    private void Start()
    {
        StartCoroutine(ReturnToMenu());
    }

    private IEnumerator ReturnToMenu()
    {
        yield return new WaitForSeconds(delayToMenu);
        SceneManager.LoadScene("Menu");
    }
}

