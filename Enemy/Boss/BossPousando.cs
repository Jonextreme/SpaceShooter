using UnityEngine;

public class BossPousando : MonoBehaviour
{
    [SerializeField] private GameObject bossPrefab; // Reference to the boss prefab

    // Instantiates the boss at the current position
    public void CreateBoss()
    {
        Instantiate(bossPrefab, transform.position, Quaternion.identity);
    }

    // Destroys this object (the spawner/landing placeholder)
    public void Destroy()
    {
        Destroy(gameObject);
    }
}
