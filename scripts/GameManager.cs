// GameManager.cs
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Godot;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    public int gunSayisi = 1;
    public int kalanMusteri = 0;

    public override void _Ready()
    {
        
    }

}