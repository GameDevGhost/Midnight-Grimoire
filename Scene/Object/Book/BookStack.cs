using Godot;
using Godot.Collections;

public partial class BookStack : Node3D
{
    private MeshInstance3D _bookMesh0;
    private MeshInstance3D _bookMesh1;
    private MeshInstance3D _bookMesh2;
    private MeshInstance3D _bookMesh3;
    private MeshInstance3D _bookMesh4;

    private readonly Array<Texture2D> _meshesToSelectFrom = [
        GD.Load<Texture2D>(applyImageToPath("black_wrap")),
        GD.Load<Texture2D>(applyImageToPath("brown_brown_wrap")),
        GD.Load<Texture2D>(applyImageToPath("brown_gold_wrap")),
        GD.Load<Texture2D>(applyImageToPath("grap_wrap")),
        GD.Load<Texture2D>(applyImageToPath("green_wrap")),
        GD.Load<Texture2D>(applyImageToPath("pure_brown_wrap")),
        GD.Load<Texture2D>(applyImageToPath("purple_wrap")),
        GD.Load<Texture2D>(applyImageToPath("red_wrap")),
    ];

    public override void _Ready()
	{
		_bookMesh0 = GetNode<MeshInstance3D>("Book0");
        _bookMesh1 = GetNode<MeshInstance3D>("Book1");
        _bookMesh2 = GetNode<MeshInstance3D>("Book2");
        _bookMesh3 = GetNode<MeshInstance3D>("Book3");
        _bookMesh4 = GetNode<MeshInstance3D>("Book4");

        _bookMesh0.Scale = new Vector3(1.0f, 1.0f, 1.0f);
	}

    private static string applyImageToPath(string image) 
    {
        return $"res://Asset/Book/{image}.png";
    }
}
