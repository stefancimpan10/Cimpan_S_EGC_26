using OpenTK.Mathematics;

namespace Egc;

/// <summary>
/// Un obiect din scenă: o formă (Mesh), transformarea ei (Transform3D) și o nuanță.
/// Față de laboratorul 4: transformarea este 3D, iar Spin rotește obiectul continuu.
/// </summary>
public sealed class SceneObject
{
    public string Name { get; }
    public Mesh Mesh { get; }
    public Transform3D Transform { get; } = new();
    public Color4 Tint = Color4.White;  
    public Vector3 Spin = Vector3.Zero;  

    public SceneObject(string name, Mesh mesh)
    {
        Name = name;
        Mesh = mesh;
    }

    /// <summary>Animația: unghiurile cresc proporțional cu timpul scurs (dt, în secunde).</summary>
    public void Update(float dt)
    {
        Transform.Rotation += Spin * dt;
    }

}
