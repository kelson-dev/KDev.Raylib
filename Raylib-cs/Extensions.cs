using System.Numerics;
using Raylib_cs;

public static class Extensions
{
    public static Vector4 ToVector4(this Color color) =>
        new(color.R / 255f, 
            color.G / 255f, 
            color.B / 255f,
            color.A / 255f);
    
    public static Color ToColor(this Vector4 vec) =>
        new((byte)(vec.X * 255), 
            (byte)(vec.Y * 255), 
            (byte)(vec.Z * 255), 
            (byte)(vec.W * 255));
    
    public static Color ToColor(this Vector4 vec, float alpha) =>
        new((byte)(vec.X * 255), 
            (byte)(vec.Y * 255), 
            (byte)(vec.Z * 255), 
            (byte)(alpha * 255));
}