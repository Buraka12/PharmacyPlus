using Godot;
using System;


[GlobalClass]
public partial class Inventory : Resource
{
    [Export] public InvSlot[] slots { get; set; } = new InvSlot[8];

    public event Action OnUpdate;

    public void insert(InvItem item)
    {
        foreach(var slot in slots)
        {
            if( slot != null && slot.item == item)
            {
                slot.amount ++;
                OnUpdate?.Invoke();
                return;
            }
        }
        foreach(var slot in slots)
        {
            if(slot != null && slot.item == null)
            {
                slot.item = item;
                slot.amount = 1;
                OnUpdate?.Invoke();
                return;
            }
        }
        GD.Print("env dolu");
    }

}
