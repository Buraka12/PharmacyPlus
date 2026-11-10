using Godot;
using System;


[GlobalClass]
public partial class Inventory : Resource
{
    [Export] public InvItem[] items { get; set; } = new InvItem[0];

}
