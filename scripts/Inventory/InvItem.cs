using Godot;
using System;

[GlobalClass]
public partial class InvItem : Resource
{
    [Export] public string Name { get; set; } = "";
    [Export] public Texture2D Texture { get; set; }

    [Export] public PackedScene model3d { get; set; }
}
