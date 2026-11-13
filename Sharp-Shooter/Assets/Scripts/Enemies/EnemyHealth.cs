using UnityEngine;

public class EnemyHealth : MonoBehaviour {

    [SerializeField] public int startingHealth;
    [SerializeField] GameObject explosionVFX;
    [SerializeField] GameObject destroyedObjectPrefab;
    [SerializeField] Healthbar healthbar;


    GameManager gameManager;
    int currentHealth;
    
    
    void Awake() {
        currentHealth = startingHealth;
    }

    void Start() { 
        gameManager = FindFirstObjectByType<GameManager>();
        gameManager.AdjustEnemiesRemaining(1);
    }

    public void TakeDamage(int amount){
        currentHealth -= amount;

        healthbar.SetHealth(currentHealth);

        if (currentHealth <= 0){
            SelfDestruct();
        }
    }

    public void SelfDestruct()
    {
        Instantiate(explosionVFX, transform.position, Quaternion.identity);
        Instantiate(destroyedObjectPrefab, transform.position, Quaternion.identity);
        gameManager.AdjustEnemiesRemaining(-1);
        Destroy(this.gameObject);
    }
}
