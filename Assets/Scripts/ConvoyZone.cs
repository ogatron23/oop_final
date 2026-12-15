using UnityEngine;

public class ConvoyZone : MonoBehaviour
{
    [SerializeField] private MeshRenderer disk;
    [SerializeField] private Color activeColor = new Color(0.2f, 1f, 0.4f, 0.35f);
    [SerializeField] private Color idleColor = new Color(1f, 0.25f, 0.2f, 0.35f);

    private bool playerInside;

    public bool PlayerInside
    {
        get { return playerInside; }
    }

    private void Start()
    {
        playerInside = false;
        disk.material.color = idleColor;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Player>() != null)
        {
            playerInside = true;
            disk.material.color = activeColor;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<Player>() != null)
        {
            playerInside = false;
            disk.material.color = idleColor;
        }
    }
}
