using Godot;

public partial class Book : Node3D
{
    [Export]
    public BookData Data { get; set; }
    private MeshInstance3D _mesh;

    public override void _Ready()
    {
        _mesh = GetChild<MeshInstance3D>(0);

        _mesh.SetSurfaceOverrideMaterial(0, new StandardMaterial3D { AlbedoTexture = Data.CoverImage });
    }
}
