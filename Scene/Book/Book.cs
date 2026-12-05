using Godot;

public partial class Book : Node3D
{
    [Export]
    public BookData Data { get; set; }
    private MeshInstance3D _mesh;

    public override void _Ready()
    {
        _mesh = GetChild<MeshInstance3D>(0);

        var coverMat = new StandardMaterial3D { AlbedoTexture = Data.CoverImage };
        _mesh.SetSurfaceOverrideMaterial(0, coverMat);
    }
}
