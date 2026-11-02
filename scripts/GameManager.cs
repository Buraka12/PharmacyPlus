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

    public ColorRect göz;

    public override void _Ready()
    {
        Instance = this;

        var transitionScene = GD.Load<PackedScene>("res://scenes/eye.tscn");
        var instance = transitionScene.Instantiate<CanvasLayer>();
        AddChild(instance);

        göz = instance.GetNode<ColorRect>("eyeRect");
    }

    public bool günBiterMi()
    {
        return kalanMusteri <= 0;
    }

    public async Task günBitir()
    {
        gunSayisi++;
        kalanMusteri = 3;
        await gözKıs(0.8f);
        await gözAc(0.8f);

    }

    public async Task gözKıs(float sure)
    {
        var tween = CreateTween();
        tween.TweenProperty(göz.Material,"shader_parameter/aciklik",0.0f,sure);
        await ToSignal(tween, Tween.SignalName.Finished);
    }

    public async Task gözAc(float sure)
    {
        var tween = CreateTween();
        tween.TweenProperty(göz.Material,"shader_parameter/aciklik",1.0f,sure);
        await ToSignal(tween, Tween.SignalName.Finished);
    }
}