using System.Numerics;
using System.Runtime.InteropServices;

namespace KDev.Raylib.types;

/// <summary>
/// Transform, vertex transformation data
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public partial struct Transform
{
    /// <summary>
    /// Translation
    /// </summary>
    public Vector3 Translation;

    /// <summary>
    /// Rotation
    /// </summary>
    public Quaternion Rotation;

    /// <summary>
    /// Scale
    /// </summary>
    public Vector3 Scale;
}
