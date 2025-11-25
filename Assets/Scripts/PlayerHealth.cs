using UnityEngine;
using UnityEngine.SceneManagement; 

public class PlayerHealth : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private int maxHealth = 50; 
    public int CurrentHealth { get; private set; }

    private bool isDead = false;

    
    public System.Action OnPlayerDeath;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    
    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        CurrentHealth -= damageAmount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, maxHealth);

        Debug.Log("Player recibió daño, vida actual: " + CurrentHealth);

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Player murió");

        var movement = GetComponent<SimplePlayerController>();
        if (movement != null)
            movement.enabled = false;

        var mouseLook = GetComponentInChildren<MouseMovement>();
        if (mouseLook != null)
            mouseLook.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        OnPlayerDeath?.Invoke();

        SceneManager.LoadScene("LoseScreen");
    }


    //private System.Collections.IEnumerator ReloadLevel()
    //{
        //yield return new WaitForSeconds(3f);
        //Scene current = SceneManager.GetActiveScene();
        //SceneManager.LoadScene(current.buildIndex);
    //}

    //public void Heal(int amount)
    //{
        //if (isDead) return;

        //CurrentHealth += amount;
        //CurrentHealth = Mathf.Clamp(CurrentHealth, 0, maxHealth);
    //}
}



