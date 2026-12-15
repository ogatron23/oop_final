using UnityEngine;

public class Pickup : MonoBehaviour
{
    [SerializeField] protected int amount = 20;

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            Apply(player);
            Destroy(gameObject);
        }
    }

    protected virtual void Apply(Player player)
    {
        Debug.Log(name + " picked up. Health: " + player.Health);
    }
}
