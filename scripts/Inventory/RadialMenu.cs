using Godot;
using System;
using System.Linq;

public partial class RadialMenu : Control
{
    [Export] public Inventory inventory { get; set; }
    public InvUISlot[] s;

    public bool isOpen { get; set; } = false;
    [Export] private float radius = 140f;

    private Vector2 virtualCursor = Vector2.Zero;

    [Export] private float maxCursorDistance = 100f;
    [Export] private float deadzone = 30f;

    private int selectedIndex = -1;

    private Control PivotPoint;

    public event Action<int> OnSlotSelected;

    public override void _Ready()
    {
        PivotPoint = GetNode<Control>("PivotPoint");
        s = GetNode<Control>("Slots").GetChildren().OfType<InvUISlot>().ToArray();

        if (inventory == null)
        {
            inventory = GD.Load<Inventory>("res://Inventory/PlayerInventory.tres");
        }
        if (inventory != null)
        {
            inventory.OnUpdate += UpdateSlots;
        }


        ArrangeSlots();
        UpdateSlots();
        Visible = isOpen;
    }

    public override void _Input(InputEvent @event)
    {
        if (!isOpen) { return; }

        if (@event is InputEventMouseMotion motion)
        {
            virtualCursor += motion.Relative;
            virtualCursor = virtualCursor.LimitLength(maxCursorDistance);
            UpdateSection();
        }
    }

    public void UpdateSection()
    {
        if (virtualCursor.Length() < deadzone)
        {
            PivotPoint.Visible = false;
            selectedIndex = -1;
            return;
        }

        float angle = virtualCursor.Angle();
        PivotPoint.Visible = true;
        
        float angleStep = Mathf.Tau / s.Length;
        float shifted = angle + (Mathf.Pi / 2f) + (angleStep / 2f);
        float normalized = Mathf.PosMod(shifted, Mathf.Tau);
        int newIndex = Mathf.FloorToInt(normalized / angleStep);

        if (newIndex != selectedIndex)
        {
            float snappedAngle = (-Mathf.Pi / 2f) + (newIndex * angleStep);
            PivotPoint.Rotation = snappedAngle;
            selectedIndex = newIndex;
        }

    }


    public override void _ExitTree()
    {
        if (inventory != null)
        {
            inventory.OnUpdate -= UpdateSlots;
        }
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("inventory"))
        {
            openInventory();
        }
        if (Input.IsActionJustReleased("inventory"))
        {
            closeInventory();
        }
    }


    public void openInventory()
    {
        isOpen = true;
        Visible = isOpen;
        virtualCursor = Vector2.Zero;
        selectedIndex = -1;
        PivotPoint.Visible = false;

    }

    public void closeInventory()
    {
        isOpen = false;
        Visible = isOpen;
        if (selectedIndex < inventory.slots.Length)
        {
            OnSlotSelected?.Invoke(selectedIndex);
        }
    }

    public void UpdateSlots()
    {
        if (s == null || inventory == null || inventory.slots == null) return;

        int count = Mathf.Min(s.Length, inventory.slots.Length);
        for (int i = 0; i < count; i++)
        {
            s[i].Updateitem(inventory.slots[i]);
        }
    }

    public void ArrangeSlots()
    {
        if (s == null || s.Length == 0) return;

        int slotCount = s.Length;
        float angleStep = Mathf.Tau / slotCount;
        float startAngle = -Mathf.Pi / 2f;

        for (int i = 0; i < slotCount; i++)
        {
            float currentAngle = startAngle + (i * angleStep);
            float x = Mathf.Cos(currentAngle) * radius;
            float y = Mathf.Sin(currentAngle) * radius;

            Control slot = s[i];
            slot.Position = new Vector2(x, y) - (slot.Size / 2f);
        }
    }
}