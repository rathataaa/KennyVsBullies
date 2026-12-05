using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class KennyHealth : MonoBehaviour
{
    [SerializeField] private int health = 100;
    [SerializeField] private int damage = 10;

    [SerializeField] private float hitCooldown = 1f; //time between hits
    [SerializeField] private TextMeshProUGUI healthText; //text that shows the health

    [SerializeField] private TextMeshProUGUI soakedText; //text that shows how many targets have been soaked

    private float hitTimer = float.NegativeInfinity; //not hit yet
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Target.soaked = 0;

        UpdateText();
    }

    void Update()
    {
      soakedText.text = "Bullies Soaked: " + Target.soaked;
    }
    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Bully"))
        {
            if (Time.time - hitTimer > hitCooldown) // only take damage if enough time has passed since last hit
            {
                health -= damage;
                hitTimer = Time.time;
                UpdateText();

                 if(health <= 0)
                {
                    SceneManager.LoadScene("introduction"); // kenny is done, back to menu.
                }
             }
        }
    }
    
    void UpdateText()
    {
        healthText.text = "Health: " + health;
    }
}

