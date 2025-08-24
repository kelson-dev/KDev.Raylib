using System.Numerics;

namespace KDev.Raylib.types;

public static unsafe partial class Rlgl
{
    /// <summary>Set shader value matrices</summary>
    public static void SetUniformMatrices(int locIndex, Matrix4x4[] mat)
    {
        fixed (Matrix4x4* p = mat)
        {
            interop.Rlgl.SetUniformMatrices(locIndex, p, mat.Length);
        }
    }
}
