using Godot;
using System;
using System.Linq;

public partial class RadialMenu : Control
{
    [Export] public Inventory inventory { get; set; }
    public InvUISlot[] s;

    public bool isOpen { get; set; } = false;
    [Export] private float radius = 140f;

    public override void _Ready()
    {
        if (inventory == null)
        {
            inventory = GD.Load<Inventory>("res://Inventory/PlayerInventory.tres");
        }

        s = GetNode<Control>("Slots").GetChildren().OfType<InvUISlot>().ToArray();

        if (inventory != null)
        {
            inventory.OnUpdate += UpdateSlots;
        }

        ArrangeSlots();
        UpdateSlots();
        Visible = isOpen;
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
            ToggleInventory();
        }
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;
        Visible = isOpen;
        Input.MouseMode = isOpen ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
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