using Godot;
using System;
using System.Security.Cryptography.X509Certificates;

public partial class Player : CharacterBody3D
{
	[Export] public Inventory inventory { get; set; }

	[ExportGroup("Speed")] 
	[Export] public float MaxSpeed = 5.0f;
	[Export] public float Acceleration = 30.0f;
	[Export] public float Friction = 45.0f;

	[ExportGroup("Jump")]
	[Export] public float JumpVelocity = 7.0f;
	[Export] public float RiseGravityMultiplier = 2.0f;
	[Export] public float FallGravityMultiplier = 2.8f;

	public const float Sens = 3.0f;

	private Node3D head;
	private RayCast3D InteractionRay;
	private IInteractable curr_target;

	private RadialMenu radialMenu;

	private Node3D handsocket;
	private Node3D currHandModel;
	private int equipedIndex = -1;

	private Vector3 defaultHandPos;
	private Vector3 hiddenHandPos;

    public override void _Ready()
	{
		handsocket = GetNode<Node3D>("Head/HandSocket");
		radialMenu = GetNode<RadialMenu>("CanvasLayer/RadialMenu");
		head = GetNode<Node3D>("Head");
		InteractionRay = GetNode<RayCast3D>("Head/Camera3D/InteractionRay");
		
		Input.MouseMode = Input.MouseModeEnum.Captured;
		radialMenu.OnSlotSelected += EquipSlot;

		defaultHandPos = handsocket.Position;
		hiddenHandPos = defaultHandPos + new Vector3 (0,-0.5f,0);
		GD.Print(defaultHandPos);
		GD.Print(hiddenHandPos);
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		handleGravity(ref velocity, delta);
		handleJump(ref velocity);
		handleMovement(ref velocity, delta);

		Velocity = velocity;
		MoveAndSlide();
	}
    public override void _Process(double delta)
    {
		handleInteract();
    }

	public override void _Input(InputEvent @event)
    {
		if (radialMenu != null && radialMenu.isOpen) {return;};

		if (Input.MouseMode != Input.MouseModeEnum.Captured)
		{
			return;
		}

		if (@event is InputEventMouseMotion)
		{
			InputEventMouseMotion motion = @event as InputEventMouseMotion;
			Rotation = new Vector3(Rotation.X,Rotation.Y - motion.Relative.X / 1000 * Sens , Rotation.Z);
			head.Rotation = new Vector3(Mathf.Clamp(head.Rotation.X - motion.Relative.Y / 1000 * Sens,Mathf.DegToRad(-85) ,Mathf.DegToRad(85)) , head.Rotation.Y , head.Rotation.Z);
		}
    }


	// Tween animations aren't ready 
	public void EquipSlot(int Index)
	{
		if(Index == equipedIndex && Index != -1){return;}
		
		if (currHandModel != null)
		{
			/*
			var handtween = CreateTween();
			handtween.SetParallel(true);
			handtween.TweenProperty(handsocket,"position",hiddenHandPos,0.2f)
				.SetTrans(Tween.TransitionType.Cubic)
				.SetEase(Tween.EaseType.Out);
			*/
			currHandModel.QueueFree();
			currHandModel = null;
		}

		equipedIndex = Index;

		if(Index < 0){return;}

		var eqSlot = inventory.slots[Index];
		if(eqSlot != null && eqSlot.item != null && eqSlot.item.model3d != null)
		{
			currHandModel = eqSlot.item.model3d.Instantiate<Node3D>();
			handsocket.AddChild(currHandModel);
		}
		else{return;}
	}

	private void handleInteract()
	{
		if (InteractionRay.IsColliding())
		{
			GodotObject colider = InteractionRay.GetCollider();
			if (colider is IInteractable target)
			{
				if (curr_target != target)
				{
					clearTarget();
					curr_target = target;
					curr_target.setHighlight(true);
				}
				if (Input.IsActionJustPressed("use"))
				{
					curr_target.interact(this);
				}
				return;
			}
		}
		clearTarget();
	}

	private void clearTarget()
	{
		if (curr_target != null)
		{
			curr_target.setHighlight(false);
			curr_target=null;
		}
	}


	public void handleMovement(ref Vector3 velocity, double delta)
	{
		Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();

		Vector3 horizontalVelocity = new Vector3(velocity.X, 0, velocity.Z);
		Vector3 targetVelocity = direction != Vector3.Zero ? direction * MaxSpeed : Vector3.Zero;
		float rate = direction != Vector3.Zero ? Acceleration : Friction;

		horizontalVelocity = horizontalVelocity.MoveToward(targetVelocity, rate * (float)delta);
		velocity.X = horizontalVelocity.X;
		velocity.Z = horizontalVelocity.Z;
	}

	public void handleJump(ref Vector3 velocity)
	{
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}
	}

	public void handleGravity(ref Vector3 velocity, double delta)
	{
		if (IsOnFloor())
			return;

		float multiplier = velocity.Y > 0 ? RiseGravityMultiplier : FallGravityMultiplier;
		velocity += GetGravity() * multiplier * (float)delta;
	}


	public void Collect(InvItem item)
	{
		inventory?.insert(item);
	}


    public override void _ExitTree()
    {
		radialMenu.OnSlotSelected -= EquipSlot;
    }

}