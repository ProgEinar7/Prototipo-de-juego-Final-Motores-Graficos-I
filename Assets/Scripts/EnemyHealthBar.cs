using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text percentText;

    [Header("Enemy")]
    [SerializeField] private EnemyAI enemy;

    private Camera mainCam;

    private void Awake()
    {
        mainCam = Camera.main;

        
        if (enemy == null)
            enemy = GetComponentInParent<EnemyAI>();

        
        if (slider == null)
            slider = GetComponentInChildren<Slider>();

        if (enemy != null && slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = enemy.MaxHealth;
            slider.value = enemy.CurrentHealth;
        }
    }

    private void LateUpdate()
    {
        if (enemy == null || slider == null) return;

        
        slider.value = enemy.CurrentHealth;

        
        if (percentText != null)
        {
            float ratio = (float)enemy.CurrentHealth / enemy.MaxHealth;
            int percent = Mathf.RoundToInt(ratio * 100f);
            percentText.text = percent + "%";
        }

        
        if (mainCam != null)
        {
            Vector3 dir = transform.position - mainCam.transform.position;
            dir.y = 0f;
            transform.rotation = Quaternion.LookRotation(dir);
        }
    }

    
    public void SetEnemy(EnemyAI e)
    {
        enemy = e;
        if (enemy != null && slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = enemy.MaxHealth;
            slider.value = enemy.CurrentHealth;
        }
    }
}


