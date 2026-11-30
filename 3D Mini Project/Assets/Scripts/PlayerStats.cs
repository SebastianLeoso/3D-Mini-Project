using UnityEngine;
using TMPro;

public class PlayerStats : MonoBehaviour
{

    public float PlayerHealth = 100f;
    public float PlayerShield;
    public float currentHealth;
    public TextMeshProUGUI healthText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = PlayerHealth;
    }

    public void TakeDamage (float enemyDamage)
    {
        currentHealth -= enemyDamage;
        Debug.Log(currentHealth);
    }

    // Update is called once per frame
    void Update()
    {
        healthText.text = currentHealth.ToString();
    }
}
