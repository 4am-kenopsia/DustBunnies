using Godot;

namespace DustBunnies.Scripts;

[GlobalClass]
public partial class ClueItem : Resource
{
    [Export] public int Id;// = -1;
    [Export] public string Name;// = "CLUE NAME GOES HERE";
    [Export] public string Desc;// = "CLUE DESCRIPTION GOES HERE! CLUE DESCRIPTION GOES HERE! CLUE DESCRIPTION GOES HERE!";
    [Export] public Texture2D Icon;// = ResourceLoader.Load<Texture2D>("res://Assets/Art/icon.svg");

    // public ClueItem(int id, string name, string desc, Texture2D icon)
    // {
    //     if (id != null) Id = id;
    //     if (name != null) Name = name;
    //     if (desc != null) Desc = desc;
    //     if (icon != null) Icon = icon;
    // }
}