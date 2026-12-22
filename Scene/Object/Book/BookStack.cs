using System;
using Godot;
using Godot.Collections;

public partial class BookStack : Node3D
{

    private static readonly Random Random = new();
    private Array<Texture2D> _meshesToSelectFrom = [
        GD.Load<Texture2D>(ApplyImageToPath("black_wrap")),
        GD.Load<Texture2D>(ApplyImageToPath("brown_brown_wrap")),
        GD.Load<Texture2D>(ApplyImageToPath("brown_gold_wrap")),
        GD.Load<Texture2D>(ApplyImageToPath("gray_wrap")),
        GD.Load<Texture2D>(ApplyImageToPath("green_wrap")),
        GD.Load<Texture2D>(ApplyImageToPath("pure_brown_wrap")),
        //GD.Load<Texture2D>(ApplyImageToPath("purple_wrap")),
        GD.Load<Texture2D>(ApplyImageToPath("red_wrap")),
    ];

    public override void _Ready()
    {
        Apply2DTextureAsSurfaceOverrideMaterial(GetNode<MeshInstance3D>("Book0"), _meshesToSelectFrom.PickRandom());
        Apply2DTextureAsSurfaceOverrideMaterial(GetNode<MeshInstance3D>("Book1"), _meshesToSelectFrom.PickRandom());
        Apply2DTextureAsSurfaceOverrideMaterial(GetNode<MeshInstance3D>("Book2"), _meshesToSelectFrom.PickRandom());
        Apply2DTextureAsSurfaceOverrideMaterial(GetNode<MeshInstance3D>("Book3"), _meshesToSelectFrom.PickRandom());
        Apply2DTextureAsSurfaceOverrideMaterial(GetNode<MeshInstance3D>("Book4"), _meshesToSelectFrom.PickRandom());
    }

    private static string ApplyImageToPath(string image)
    {
        return $"res://Asset/Book/{image}.png";
    }

    private static void Apply2DTextureAsSurfaceOverrideMaterial(MeshInstance3D mesh, Texture2D texture)
    {
        mesh.SetSurfaceOverrideMaterial(0, new StandardMaterial3D()
        {
            AlbedoTexture = texture,
        });

        mesh.Scale = new Vector3(1, GenerateRandomScaleNumber(), 1);
    }

    private static float GenerateRandomScaleNumber()
    {
        return (float)((Random.NextDouble() * 0.2) + 0.9);
    }
}
