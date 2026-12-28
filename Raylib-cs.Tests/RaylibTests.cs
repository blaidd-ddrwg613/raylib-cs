using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Xunit;

namespace Raylib_cs.Tests;

public static class BlittableHelper
{
    public static bool IsBlittable<T>()
    {
        return !RuntimeHelpers.IsReferenceOrContainsReferences<T>();
    }
}

public class RaylibTests
{
    private static void CheckType<T>() where T : unmanaged
    {
        Assert.True(BlittableHelper.IsBlittable<T>());
    }

    [Fact]
    public void CheckTypes()
    {
        CheckType<Color>();
        CheckType<Rectangle>();
        CheckType<Image>();
        CheckType<Texture2D>();
        CheckType<RenderTexture2D>();
        CheckType<NPatchInfo>();
        CheckType<GlyphInfo>();
        CheckType<Font>();
        CheckType<Camera2D>();
        CheckType<Camera3D>();
        CheckType<Mesh>();
        CheckType<Shader>();
        CheckType<MaterialMap>();
        CheckType<Material>();
        CheckType<Transform>();
        CheckType<BoneInfo>();
        CheckType<Model>();
        CheckType<ModelSkeleton>();
        CheckType<ModelAnimation>();
        CheckType<Ray>();
        CheckType<RayCollision>();
        CheckType<BoundingBox>();
        CheckType<Wave>();
        CheckType<AudioStream>();
        CheckType<Sound>();
        CheckType<Music>();
        CheckType<VrDeviceInfo>();
        CheckType<VrStereoConfig>();
        CheckType<RenderBatch>();
    }

    [Fact]
    public void CheckRaylib62NativeBindings()
    {
        Assert.Equal("6.2", Raylib.RAYLIB_VERSION);

        Vector2 mid = Raylib.GetSplinePointBezierQuadratic(new Vector2(0, 0), new Vector2(1, 2), new Vector2(2, 0), 0.5f);
        Assert.Equal(1.0f, mid.X, precision: 4);
        Assert.Equal(1.0f, mid.Y, precision: 4);

        string cwd = Environment.CurrentDirectory;
        Assert.True((bool)Raylib.IsPathDirectory(cwd));
        Assert.True((bool)Raylib.IsPathAbsolute(cwd));

        Image dst = Raylib.GenImageColor(32, 32, Color.Black);
        Image src = Raylib.GenImageColor(8, 8, Color.White);
        try
        {
            Raylib.ImageColorContrast(ref dst, 10);
            Raylib.ImageDrawRectangleLines(ref dst, 2, 2, 10, 10, Color.Red);
            Raylib.ImageDrawRectangleLinesEx(ref dst, new Rectangle(4, 4, 12, 12), 2, Color.Green);
            Raylib.ImageDrawRectanglePro(ref dst, new Rectangle(16, 16, 6, 6), new Vector2(3, 3), 45.0f, Color.Blue);
            Raylib.ImageDrawRectangleGradientEx(ref dst, new Rectangle(0, 0, 8, 8), Color.Red, Color.Green, Color.Blue, Color.Yellow);
            Raylib.ImageDrawTriangleGradient(ref dst, new Vector2(0, 0), new Vector2(0, 8), new Vector2(8, 8), Color.Red, Color.Green, Color.Blue);
            Raylib.ImageDrawCircleGradient(ref dst, new Vector2(16, 16), 4.0f, Color.White, Color.Black);
            Raylib.ImageDrawLineStrip(ref dst, [new Vector2(0, 0), new Vector2(10, 10), new Vector2(20, 0)], Color.White);
            Raylib.ImageDrawImage(ref dst, src, 0, 0, Color.White);
            Raylib.ImageDrawImageEx(ref dst, src, new Vector2(8, 8), 0.0f, 1.0f, Color.White);
            Raylib.ImageDrawImageRec(ref dst, src, new Rectangle(0, 0, 4, 4), new Vector2(12, 12), Color.White);
            Raylib.ImageDrawImagePro(ref dst, src, new Rectangle(0, 0, 8, 8), new Rectangle(16, 16, 8, 8), Vector2.Zero, 0.0f, Color.White);
        }
        finally
        {
            Raylib.UnloadImage(src);
            Raylib.UnloadImage(dst);
        }
    }
}
