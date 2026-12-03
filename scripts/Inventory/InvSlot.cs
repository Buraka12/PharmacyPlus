using Godot;
using System;


[GlobalClass]
public partial class InvSlot : Resource
{
    
    [Export] public InvItem item {get;set;}
    [Export] public int amount {get;set;}


}
