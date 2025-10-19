using JetBrains.Annotations;
using UnityEngine;

public class ExplosionController : MonoBehaviour
{
    public void Destroying()
    {
        Destroy(gameObject); 
    }
}
