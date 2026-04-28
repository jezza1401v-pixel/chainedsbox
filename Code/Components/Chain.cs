using Sandbox;

public sealed class Chain : Component
{
	[Property, Sync] public GameObject Player1 { get; set; }
	[Property, Sync] public GameObject Player2 { get; set; }
	[Property, Sync] public float MaxDistance { get; set; } = 150f;
	[Property, Sync] public float SpringForce { get; set; } = 500f;

	protected override void OnFixedUpdate()
	{
		if ( !Player1.IsValid() || !Player2.IsValid() ) return;

		var distance = Player1.Transform.Position.Distance( Player2.Transform.Position );

		if ( distance > MaxDistance )
		{
			var dir = (Player1.Transform.Position - Player2.Transform.Position).Normal;
			var diff = distance - MaxDistance;

			// We try to use CharacterController for velocity modifications, fallback to PlayerController or Rigidbody.
			var p1Cc = Player1.Components.Get<CharacterController>();
			var p2Cc = Player2.Components.Get<CharacterController>();

			var p1Pc = Player1.Components.Get<PlayerController>();
			var p2Pc = Player2.Components.Get<PlayerController>();

			var p1Rb = Player1.Components.Get<Rigidbody>();
			var p2Rb = Player2.Components.Get<Rigidbody>();

			var force = dir * diff * SpringForce * Time.Delta;

			if (p1Cc.IsValid())
			{
				p1Cc.Velocity -= force;
			}
			else if (p1Pc.IsValid())
			{
				p1Pc.Velocity -= force;
			}
			else if (p1Rb.IsValid())
			{
				p1Rb.Velocity -= force;
			}

			if (p2Cc.IsValid())
			{
				p2Cc.Velocity += force;
			}
			else if (p2Pc.IsValid())
			{
				p2Pc.Velocity += force;
			}
			else if (p2Rb.IsValid())
			{
				p2Rb.Velocity += force;
			}
		}
	}

	protected override void OnUpdate()
	{
		if ( !Player1.IsValid() || !Player2.IsValid() ) return;
		Gizmo.Draw.Line( Player1.Transform.Position, Player2.Transform.Position );
	}
}
