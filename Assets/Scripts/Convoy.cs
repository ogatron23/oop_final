using UnityEngine;

public class Convoy : MonoBehaviour
{
    [SerializeField] private float speed = 3f;
    [SerializeField] private float routeLength = 185f;
    [SerializeField] private ConvoyZone zone;

    private ConvoyData data;
    private float progress;
    private float startZ;

    public float Progress
    {
        get { return progress; }
        set
        {
            if (value < 0f)
            {
                value = 0f;
            }
            if (value > data.RouteLength)
            {
                value = data.RouteLength;
            }
            progress = value;
        }
    }

    public bool HasArrived
    {
        get { return progress >= data.RouteLength; }
    }

    private void Start()
    {
        data = new ConvoyData(speed, routeLength);
        startZ = transform.position.z;
        Progress = 0f;
    }

    private void Update()
    {
        if (HasArrived)
        {
            return;
        }

        if (zone.PlayerInside)
        {
            Progress = Progress + data.Speed * Time.deltaTime;
            transform.position = new Vector3(transform.position.x, transform.position.y, startZ + Progress);

            if (HasArrived)
            {
                Debug.Log("Convoy arrived");
            }
        }
    }
}
