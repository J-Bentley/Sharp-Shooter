using System.Collections;
using UnityEngine;

public class DestroyedObject : MonoBehaviour {

    // Robots, turrets, spawn gates, barrels, crates all have "destroyed version" that this is on

    [Range (0,1)]
    [SerializeField] float chanceOfAmmoDrop; // 0.7 = 70 percent chance of ammo dropping
    [SerializeField] GameObject droppedAmmoPickupPrefab;

    [SerializeField] float destroyPeicesTimer;

    void Start()
    {
        ChanceOfAmmoDrop();
        StartCoroutine(DestroyPrefabPeices());
    }
    
    void ChanceOfAmmoDrop()
    {
        float randomFloat = Random.Range(0, 1);
        if (randomFloat < chanceOfAmmoDrop)
        {
            Instantiate(droppedAmmoPickupPrefab, transform.position, Quaternion.identity);
        }
    }

    IEnumerator DestroyPrefabPeices()
    {
        yield return new WaitForSeconds(destroyPeicesTimer);
        Destroy(this.gameObject);
    }

    
}