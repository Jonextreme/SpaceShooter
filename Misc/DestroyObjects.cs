using UnityEngine;

public class DestroyObjects : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy")) 
        {
            collision.GetComponent<Enemies>().TakeDamage(100000); // Kill the enemy instantly
        } 
        Destroy(collision.gameObject);
    }
}
