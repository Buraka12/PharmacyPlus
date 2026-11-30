using System;
using System.Threading.Tasks;
using Godot;

public enum StationType
{
    Yatak,
    Mikser,
    Ekstraksiyon,
    Satış,
    Vent
}

public partial class Workbench : StaticBody3D, IInteractable 
{
    private MeshInstance3D tmesh;
    private Material highlight;

    [Export] private StationType Type;

    private bool uyuyorMu = false;

    public override void _Ready()
    {
        
        if (tmesh == null)
        {
            tmesh = GetChild<MeshInstance3D>(0);
            highlight = GD.Load<Material>("res://assets/Outline.tres");
        }
    }

    public void setHighlight(bool state)
    {
        if (tmesh != null)
        {
            if (state)
            {
                //tmesh.Mesh.SurfaceSetMaterial(0,highlight);
                tmesh.MaterialOverlay = highlight;
                /*foreach(MeshInstance3D child in tmesh.GetChildren())
                {
                    child.MaterialOverlay = highlight;
                }
                */
            }
            else
            {
                //tmesh.Mesh.SurfaceSetMaterial(0,null);
                tmesh.MaterialOverlay = null;
                /*foreach(MeshInstance3D child in tmesh.GetChildren())
                {
                    child.MaterialOverlay = null;
                }
                */
            }
        }
    }

    public void interact(Player player)
    {
        switch (Type)
        {
            case StationType.Yatak:
                trySleep();
                break;
            case StationType.Mikser:
                mixer();
                break;
            case StationType.Satış:
                sat();
                break;
            case StationType.Ekstraksiyon:
                exteract();
                break;
            case StationType.Vent:
                break;
        }
    }
    private void sat()
    {
        GD.Print("sat amk");
    }

    private void exteract()
    {
        GD.Print("extracting");
    }
    private void mixer()
    {
        GD.Print("mixmix mixmix");
    }

    private void trySleep()
    {
        

        if (!uyuyorMu && GameManager.Instance.günBiterMi())
        {
            uyuyorMu = true;
            GameManager.Instance.günBitir();
            uyuyorMu = false;
        }
        else
        {
            GD.Print($"Müşteri bitene kadar uyunmaz , kalan müşteri : {GameManager.Instance.kalanMusteri}");
        }
    }
}