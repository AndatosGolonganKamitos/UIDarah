using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private Slider healthBar;

    [SerializeField] private int maxHealth = 3;
    [SerializeField] private static int lives = 3;

    [SerializeField] private float fallLimit = -10f;

    [SerializeField] private TextMeshProUGUI livesText;

    private int currentHealth;

    void Start()
    {
        // reset lives kalau habis
        if (lives <= 0)
        {
            lives = 3;
        }

        currentHealth = maxHealth;

        // cari health bar otomatis
        if (healthBar == null)
        {
            healthBar = FindFirstObjectByType<Slider>();
        }

        // cari text lives otomatis
        if (livesText == null)
        {
            livesText = GameObject.Find("LivesText")
                .GetComponent<TextMeshProUGUI>();
        }

        healthBar.maxValue = maxHealth;

        UpdateHealthUI();
        UpdateLivesUI();
    }

    void Update()
    {
        // kalau jatuh
        if (transform.position.y < fallLimit)
        {
            Die();
        }

        // test damage pakai tombol H
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(1);
        }
    }

    // kena damage
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        UpdateHealthUI();

        Debug.Log("Player kena damage!");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // update health bar
    void UpdateHealthUI()
    {
        healthBar.value = currentHealth;
    }

    // update text lives
    void UpdateLivesUI()
    {
        livesText.text = "Lives : " + lives;
    }

    // mati
    void Die()
    {
        lives--;

        UpdateLivesUI();

        Debug.Log("Sisa Nyawa : " + lives);

        if (lives > 0)
        {
            Destroy(gameObject);

            FindFirstObjectByType<PlayerSpawner>()
                .SpawnPlayer();
        }
        else
        {
            Debug.Log("GAME OVER");

            Destroy(gameObject);
        }
    }

    // kalau nabrak enemy
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }
}