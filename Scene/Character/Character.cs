using Godot;

public partial class Character : CharacterBody3D
{
	[Export] public float Speed = 2.0f;
	[Export] public float SprintMultiplier = 2.1f;
	[Export] public float JumpVelocity = 4.5f;
	[Export] public float Acceleration = 12.0f;
	[Export] public float MouseSensitivity = 0.002f;

	private readonly float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

	private Camera3D _camera;
	private Node3D _headPosition;
	private CollisionShape3D _collisionShape;
	private RayCast3D _eyeline;

	public override void _Ready()
	{
		_camera = GetNode<Camera3D>("%Camera3D");
		_headPosition = GetNode<Node3D>("Head");
		_collisionShape = GetNode<CollisionShape3D>("CollisionShape3D");
		_eyeline = GetNode<RayCast3D>("%RayCast3D");
		_eyeline.AddException(this); // don't hit your own capsule

		Input.MouseMode = Input.MouseModeEnum.Captured;

		AddKeyAction("move_forward", Key.W);
		AddKeyAction("move_back", Key.S);
		AddKeyAction("move_left", Key.A);
		AddKeyAction("move_right", Key.D);
		AddKeyAction("jump", Key.Space);
		AddKeyAction("sprint", Key.Shift);
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured)
		{
			// Yaw rotates the body, pitch rotates only the head/camera.
			RotateY(-motion.Relative.X * MouseSensitivity);

			var rot = _headPosition.Rotation;
			rot.X = Mathf.Clamp(rot.X - motion.Relative.Y * MouseSensitivity,
								Mathf.DegToRad(-89f), Mathf.DegToRad(89f));
			_headPosition.Rotation = rot;
			_eyeline.Rotation = rot;
		}

		if (@event.IsActionPressed("ui_cancel"))
		{
			Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured
				? Input.MouseModeEnum.Visible
				: Input.MouseModeEnum.Captured;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		var velocity = Velocity;
		float dt = (float)delta;

		if (!IsOnFloor())
			velocity.Y -= _gravity * dt;
		else if (Input.IsActionJustPressed("jump"))
			velocity.Y = JumpVelocity;

		Vector2 input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
		Vector3 direction = (Transform.Basis * new Vector3(input.X, 0, input.Y)).Normalized();

		float speed = Input.IsActionPressed("sprint") ? Speed * SprintMultiplier : Speed;
		var horizontal = new Vector3(velocity.X, 0, velocity.Z);
		horizontal = horizontal.Lerp(direction * speed, Acceleration * dt);

		velocity.X = horizontal.X;
		velocity.Z = horizontal.Z;

		Velocity = velocity;
		MoveAndSlide();
	}

	private void CheckEyelineCast()
	{
		// // at the end of _PhysicsProcess():
		// var hit = _eyeline.IsColliding() ? _eyeline.GetCollider() as Highlightable : null;

		// if (hit != _current)
		// {
		// 	if (IsInstanceValid(_current)) _current.SetHighlighted(false);
		// 	hit?.SetHighlighted(true);
		// 	_current = hit;
		// }
	}

	private static void AddKeyAction(string action, Key key)
	{
		if (InputMap.HasAction(action)) return;
		InputMap.AddAction(action);
		InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = key });
	}
}
