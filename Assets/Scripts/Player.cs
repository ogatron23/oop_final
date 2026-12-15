using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private int maxHealth = 100;

    private Rigidbody rb;
    private int health;

    public int Health
    {
        get { return health; }
        set
        {
            if (value < 0)
            {
                value = 0;
            }
            if (value > maxHealth)
            {
                value = maxHealth;
            }
            health = value;
        }
    }

    public bool IsAlive
    {
        get { return health > 0; }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        Health = maxHealth;
    }

    private void Update()
    {
        if (!IsAlive)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        rb.linearVelocity = new Vector3(x * moveSpeed, rb.linearVelocity.y, z * moveSpeed);
    }
}
