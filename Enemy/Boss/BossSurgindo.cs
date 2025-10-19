using UnityEngine;

public class BossSurgindo : MonoBehaviour
{
    [SerializeField] private GameObject bossLanding;
    public void Destroy()
    {
        Destroy(gameObject);
    }
    public void ActiveBossPousando()
    {
        Instantiate(bossLanding, transform.position, Quaternion.identity);
    }
}
