using Sandbox;
using System.Linq;

public sealed class PlayerMovement : Component
{
	[Property] public float MoveSpeed { get; set; } = 200f;
	[Property] public float JumpForce { get; set; } = 400f;

	private CharacterController _cc;
	private Rigidbody _rb;
	private CameraComponent _camera;

	protected override void OnStart()
	{
		_cc = Components.Get<CharacterController>();
		_rb = Components.Get<Rigidbody>();
	}

	protected override void OnUpdate()
	{
		if ( IsProxy ) return;

		if ( !_camera.IsValid() )
		{
			_camera = Scene.GetAllComponents<CameraComponent>().FirstOrDefault();
		}

		if ( _camera.IsValid() )
		{
			// simple third person camera
			_camera.Transform.Position = Transform.Position + Vector3.Up * 100f + Vector3.Backward * 200f;
			_camera.Transform.Rotation = Rotation.LookAt( (Transform.Position - _camera.Transform.Position).Normal );
		}
	}

	protected override void OnFixedUpdate()
	{
		if (IsProxy) return;

		var moveInput = Input.AnalogMove;
		var jumpInput = Input.Pressed("jump");

		if (_cc.IsValid())
		{
			// Simple character controller movement
			var velocity = new Vector3(moveInput.x, moveInput.y, 0) * MoveSpeed;

			if (jumpInput && _cc.IsOnGround)
			{
				velocity.z = JumpForce;
			}
			else
			{
				velocity.z = _cc.Velocity.z - 800f * Time.Delta; // Gravity
			}

			_cc.Velocity = velocity;
			_cc.Move();
		}
		else if (_rb.IsValid())
		{
			// Rigidbody based movement
			var force = new Vector3(moveInput.x, moveInput.y, 0) * MoveSpeed * Time.Delta * 1000f;
			_rb.ApplyForce(force);

			if (jumpInput)
			{
				// very simple jump check
				var tr = Scene.Trace.Ray(Transform.Position, Transform.Position + Vector3.Down * 20f).Run();
				if (tr.Hit)
				{
					_rb.ApplyForce(Vector3.Up * JumpForce * 1000f);
				}
			}
		}
	}
}
