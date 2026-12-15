public class ConvoyData
{
    private float speed;
    private float routeLength;

    public float Speed
    {
        get { return speed; }
    }

    public float RouteLength
    {
        get { return routeLength; }
    }

    public ConvoyData(float speed, float routeLength)
    {
        this.speed = speed;
        this.routeLength = routeLength;
    }
}
