using Godot;
using System;

public partial class InvSlot : Control
{
    //update item texture func
    public void Updateitem(InvItem item)
    {
        TextureRect textureRect = GetNode<TextureRect>("Panel/TextureRect");
        if (item != null)
        {
            textureRect.Texture = item.Texture;
        }
        else
        {
            textureRect.Texture = null;
        }
    }
}
