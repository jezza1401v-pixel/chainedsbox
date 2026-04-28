using Sandbox;

public sealed class FallZone : Component, Component.ITriggerListener
{
	[Property] public GameObject SpawnPoint { get; set; }

	public void OnTriggerEnter( Collider other )
	{
		var player = other.GameObject.Root;
		if ( player.Tags.Has("player") || player.Components.Get<CharacterController>() != null || player.Components.Get<PlayerController>() != null )
		{
			// Reset position
			player.Transform.Position = SpawnPoint.IsValid() ? SpawnPoint.Transform.Position : Vector3.Zero;

			// Reset velocity if they have a rigidbody or character controller
			var rb = player.Components.Get<Rigidbody>();
			if ( rb.IsValid() )
			{
				rb.Velocity = Vector3.Zero;
			}

			var cc = player.Components.Get<CharacterController>();
			if ( cc.IsValid() )
			{
				cc.Velocity = Vector3.Zero;
			}
		}
	}

	public void OnTriggerExit( Collider other )
	{
	}
}
