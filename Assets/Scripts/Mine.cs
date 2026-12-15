public class Mine : Pickup
{
    protected override void Apply(Player player)
    {
        player.Health = player.Health - amount;
        base.Apply(player);
    }
}
