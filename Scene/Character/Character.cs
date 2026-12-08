using Godot;

public partial class Character : CharacterBody3D
{
	private float _runSpeed = 5.5f;
	private float _walkSpeed = 3.0f;
	private float _crouchSpeed = 1.8f;
	private float _speed;

	private float _jumpVelocity = 7.0f;

	private const float StandingHeight = 1.85f;
	private const float CrouchingHeight = 1.38f;

	private Camera3D _camera;
	private Node3D _headPosition;
	private RayCast3D _ceilingDetector;
	private CollisionShape3D _collisionShape;
	private MeshInstance3D _meshInstance;

	public override void _Ready()
	{
		_camera = GetNode<Camera3D>("%Camera3D");
		_headPosition = GetNode<Node3D>("%HeadPosition");
		_ceilingDetector = GetNode<RayCast3D>("CeilingDetector");
		_collisionShape = GetNode<CollisionShape3D>("CollisionShape3D");
		_meshInstance = GetNode<MeshInstance3D>("MeshInstance3D");

		_speed = _runSpeed;
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion mouseMotion)
		{
			Vector3 bodyRotation = RotationDegrees;
			bodyRotation.Y -= mouseMotion.Relative.X / 10.0f;
			RotationDegrees = bodyRotation;

			Vector3 cameraRotation = _camera.RotationDegrees;
			cameraRotation.X = Mathf.Clamp(cameraRotation.X - mouseMotion.Relative.Y / 10.0f, -90.0f, 90.0f);
			_camera.RotationDegrees = cameraRotation;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		float dt = (float)delta;
		Vector3 velocity = Velocity;

		if (!IsOnFloor())
		{
			velocity += GetGravity() * 2.0f * dt;
		}

		// Jump with Space - only if on floor and no ceiling above
		if (Input.IsKeyPressed(Key.Space) && IsOnFloor() && !_ceilingDetector.IsColliding())
		{
			velocity.Y = _jumpVelocity;
		}

		var capsule = (CapsuleShape3D)_collisionShape.Shape;

		float targetHeight = _ceilingDetector.IsColliding() ? CrouchingHeight : StandingHeight;
		capsule.Height = Mathf.Lerp(capsule.Height, targetHeight, 0.1f);

		if (IsOnFloor())
		{
			_speed = _runSpeed;
			// Crouch with Control
			if (Input.IsKeyPressed(Key.Ctrl))
				_speed = _crouchSpeed;
			// Walk with Shift
			else if (Input.IsKeyPressed(Key.Shift))
				_speed = _walkSpeed;
		}

		if (Input.IsKeyPressed(Key.Ctrl))
			capsule.Height = Mathf.Lerp(capsule.Height, CrouchingHeight, 0.1f);

		((CapsuleMesh)_meshInstance.Mesh).Height = capsule.Height;

		Vector3 headPosition = _headPosition.Position;
		headPosition.Y = capsule.Height - 0.25f;
		_headPosition.Position = headPosition;

		// Movement inputs
		Vector2 inputDir = Vector2.Zero;
		// Forward (W or Z)
		if (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Z))
			inputDir.Y -= 1;
		// Backward (S)
		if (Input.IsKeyPressed(Key.S))
			inputDir.Y += 1;
		// Left (A or Q)
		if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Q))
			inputDir.X -= 1;
		// Right (D)
		if (Input.IsKeyPressed(Key.D))
			inputDir.X += 1;

		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * _speed;
			velocity.Z = direction.Z * _speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(velocity.X, 0, _speed);
			velocity.Z = Mathf.MoveToward(velocity.Z, 0, _speed);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
