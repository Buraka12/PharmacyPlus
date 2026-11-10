using Godot;
using System;
using System.Linq;

public partial class InvUi : Control
{
    private Inventory inventory = ResourceLoader.Load<Inventory>("res://Inventory/PlayerInventory.tres");
    private InvSlot[] slots;

    public bool isOpen { get; set; } = false;
    
    public override void _Ready()
    {
        slots = GetNode<TextureRect>("TextureRect").GetChildren().Cast<InvSlot>().ToArray();

        update_slots();
        Visible = isOpen;
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("inventory"))
        {
            ToggleInventory();
        }

    }

    public void update_slots()
    {
        for(int i = 0; i < slots.Length; i++)
        {
            slots[i].Updateitem(inventory.items[i]);
        }
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;
        Visible = isOpen;
        if (isOpen)
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
        }
        else
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }
    }

}
