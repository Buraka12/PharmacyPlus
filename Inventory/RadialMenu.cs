using Godot;
using System;
using System.Security.Cryptography.X509Certificates;

[Tool]
public partial class RadialMenu : Control
{
    
    public Control s;
    private float radius = 140f;

    [Export]
    public float Radius
    {
        get => radius;
        set
        {
            radius = value;
            ArrangeSlots();
        }
        
    }   


    public override void _Ready()
    {
        s = GetNode<Control>("Slots");
        ArrangeSlots();
    }


    public void ArrangeSlots()
    {
        s = GetNode<Control>("Slots");
        var slots = new System.Collections.Generic.List<Control>();
        foreach (Node child in s.GetChildren())
        {
            // Arka plan resmi hariç, sadece slot panellerini al
            if (child is Control control)
            {
                GD.Print("zort");
                slots.Add(control);
            }
        }

        int slotCount = slots.Count;
        if (slotCount == 0) return;

        // Her slot arasındaki açı (8 slot için 45 derece = PI / 4 radyan)
        float angleStep = Mathf.Tau / slotCount; // Tau = 2 * PI (360 derece)
        float startAngle = -Mathf.Pi / 2f;      // -90 derece (Saat 12 yönü)

        for (int i = 0; i < slotCount; i++)
        {
            float currentAngle = startAngle + (i * angleStep);

            // Çember üzerindeki koordinat
            float x = Mathf.Cos(currentAngle) * radius;
            float y = Mathf.Sin(currentAngle) * radius;

            Control slot = slots[i];
            
            // Slotun sol üst köşesini değil, tam merkezini hizada tutmak için:
            slot.Position = new Vector2(x, y) - (slot.Size / 2f);
        }
    }
}
