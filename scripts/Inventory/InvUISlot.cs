using Godot;

public partial class InvUISlot : Control
{
    public void Updateitem(InvSlot slot)
    {
        TextureRect textureRect = GetNode<TextureRect>("Panel/TextureRect");
        Label amountlabel = GetNode<Label>("Panel/Amount");
        Label  namelabel = GetNode<Label>("Panel/Name");

        if (slot != null && slot.item != null)
        {
            textureRect.Texture = slot.item.Texture;
            amountlabel.Visible = slot.amount > 1;
            amountlabel.Text = slot.amount.ToString();
            namelabel.Text = slot.item.Name;
        }
        else
        {
            textureRect.Texture = null;
            amountlabel.Visible = false;
            amountlabel.Text = "";
            namelabel.Text = null;
        }
    }
}