# Convoy Escort

A small 3D Unity game. You escort a convoy down a long road: the convoy only moves while you stand inside the zone around it. Mines on the road take your health, and health packs give it back.

Controls: WASD or arrow keys to move.

## Roles (Step 1)

- Main character = `Player` (Player.cs)
- Protected value = `Health` in Player (never below 0, never above maxHealth), calculated property `IsAlive`
- Decreases it = `Mine` (Mine.cs)
- Increases it = `HealthPack` (HealthPack.cs)
- Data class = `ConvoyData(speed, routeLength)` (ConvoyData.cs), created in `Convoy.Start()`

## Inheritance (Step 2)

- Base class = `Pickup : MonoBehaviour` (Pickup.cs)
  - shared touch code (`OnTriggerEnter`, `GetComponent`, `Destroy`) is written once, here
  - `protected int amount` for the children
  - `protected virtual void Apply(Player player)`
- Child classes:
  - `Mine : Pickup` overrides `Apply` and lowers health by `amount`, then calls `base.Apply()`
  - `HealthPack : Pickup` overrides `Apply` and raises health by `amount`, then calls `base.Apply()`

## Extra mechanic

`Convoy` + `ConvoyZone`: the convoy moves forward only while the player is inside its zone. The zone is red when the player is outside and green when the player is inside. `Convoy.Progress` is guarded between 0 and the route length.

## Scene

Open `Assets/Scenes/TestArena.unity` and press Play.
