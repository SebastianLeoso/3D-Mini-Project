using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{

    public float PlayerHealth = 100f;
    public float PlayerShield;
    public float currentHealth;
    public TextMeshProUGUI healthText;
    [SerializeField] private Image damageImage;
    [SerializeField] private float flashAlpha = 0.4f;
    [SerializeField] private float fadeSpeed = 3f;
    private Color currentColor;
    public bool PlayerCanInteract;
    [SerializeField] GameObject DescriptiveTxt;
    [SerializeField] GameObject MissingKeyTxt;
    public bool PuzzleSolved = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = PlayerHealth;
        currentColor = damageImage.color;
        currentColor.a = 0f;
        damageImage.color = currentColor;
        PlayerCanInteract = false;
    }

    //In this simple method, the player's current health is subtracted by whatever value is sent through the method. A visual effect method is then called.
    public void TakeDamage (float enemyDamage)
    {
        currentHealth -= enemyDamage;
        TriggerDamageFlash();
    }

    // In update I check if the player is dead, if the visual effects need to be played and if the player is able to interact with anything.
    void Update()
    {
        if (currentHealth <= 0)
        {
            SceneManager.LoadScene("SampleScene");
        }
        healthText.text = currentHealth.ToString();
        if (currentColor.a > 0f)
        {
            currentColor.a = Mathf.MoveTowards(currentColor.a, 0f, fadeSpeed * Time.deltaTime);
            damageImage.color = currentColor;
        }

        if (PlayerCanInteract)
        {
            if (PuzzleSolved && Input.GetKeyDown(KeyCode.E))
            {
                SceneManager.LoadScene("VICTORY!");
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                DescriptiveTxt.SetActive(false);
                MissingKeyTxt.SetActive(true);
            }
        }
    }

    public void TriggerDamageFlash()
    {
        currentColor.a = flashAlpha;
        damageImage.color = currentColor;
    }

    // This OnTriggerEnter handles everything the player can interact with by moving into them.
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Door"))
        {
            PlayerCanInteract = true;
            DescriptiveTxt.SetActive(true);
        }
        if (other.CompareTag("Medkit"))
        {
            currentHealth = Mathf.Min(currentHealth + 50f, PlayerHealth);
            other.gameObject.SetActive(false);
        }
        if (other.CompareTag("Key"))
        {
            PuzzleSolved = true;
            other.gameObject.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Door"))
        {
            PlayerCanInteract = false;
            DescriptiveTxt.SetActive(false);
            MissingKeyTxt.SetActive(false);

        }
    }

    
}
