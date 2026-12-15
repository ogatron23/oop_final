using UnityEngine;

public class HealthPack : MonoBehaviour
{
    [SerializeField] private int healAmount = 20;

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.Health = player.Health + healAmount;
            Debug.Log("Health pack! Health: " + player.Health);
            Destroy(gameObject);
        }
    }
}
