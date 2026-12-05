using Godot;
using Godot.Collections;

[GlobalClass]
public partial class BookData : Resource
{
    [Export]
    public string Title { get; set; }

    [Export]
    public Texture2D CoverImage { get; set; }

    [Export]
    public Array<string> Pages { get; set; } = [];
}
