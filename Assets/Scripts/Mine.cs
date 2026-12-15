using UnityEngine;

public class Mine : MonoBehaviour
{
    [SerializeField] private int damage = 25;

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.Health = player.Health - damage;
            Debug.Log("Mine! Health: " + player.Health);
            Destroy(gameObject);
        }
    }
}
