using HalconDotNet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

internal static class LegacyAdjustRegression
{
    // Execute the existing Vision.dll without copying or changing its correction algorithm.
    public static void Run(string heightFilePath, string visionAssemblyPath)
    {
        using (var input = new HImage(heightFilePath))
        {
            AssertHeightImage(input, 64, 64, "exported height PNG");
            using (var valid = input.Threshold(1.0, 65535.0))
                Check(valid.Area.D >= 100, "Height PNG has fewer than 100 valid pixels.");
        }

        Assembly assembly = Assembly.LoadFrom(Path.GetFullPath(visionAssemblyPath));
        Type visionType = assembly.GetType("VisionLin.Vision", true);
        object vision = Activator.CreateInstance(visionType);
        try
        {
            var loaded = (HImage)Invoke(visionType, vision, "LoadFileImage", heightFilePath);
            AssertHeightImage(loaded, 64, 64, "legacy file load");

            var running = (HImage)Invoke(visionType, vision, "ImageRun", loaded, false, 0.0, false, "row");
            AssertHeightImage(running, 64, 64, "legacy rotation/mirror stage");

            var horizontal = (HImage)Invoke(visionType, vision, "ImageAdjust", running,
                27, 2, 32, 8, 32, 55, 8, 12, 32768, 65535, false);
            AssertHeightImage(horizontal, 48, 25, "legacy horizontal correction");
            AssertValidOutput(horizontal, "legacy horizontal correction");

            // ImageAdjust owns the returned object and disposes its previous result here.
            var vertical = (HImage)Invoke(visionType, vision, "ImageAdjust", running,
                27, 2, 20, 8, 40, 55, 8, 12, 32768, 65535, true);
            AssertHeightImage(vertical, 48, 45, "legacy vertical correction");
            AssertValidOutput(vertical, "legacy vertical correction");
        }
        finally
        {
            // Loaded, running and adjusted images belong to the Vision instance.
            // Clear its fields and release each distinct wrapper once, including on failure.
            var released = new List<HImage>();
            foreach (string name in new[] { "_image", "_imageRun", "_imageAdjust" })
            {
                FieldInfo field = visionType.GetField(name, BindingFlags.Public | BindingFlags.Instance);
                var owned = (HImage)field.GetValue(vision);
                field.SetValue(vision, null);
                if (owned == null || released.Exists(item => ReferenceEquals(item, owned))) continue;
                released.Add(owned);
                owned.Dispose();
            }
        }
    }

    private static object Invoke(Type type, object instance, string method, params object[] arguments)
    {
        try { return type.GetMethod(method, BindingFlags.Public | BindingFlags.Instance).Invoke(instance, arguments); }
        catch (TargetInvocationException ex)
        {
            throw new InvalidOperationException("Existing Vision." + method + " failed.", ex.InnerException ?? ex);
        }
    }

    private static void AssertHeightImage(HImage image, int expectedWidth, int expectedHeight, string stage)
    {
        Check(image != null && image.CountChannels() == 1, stage + " must contain one channel.");
        string type;
        int width, height;
        image.GetImagePointer1(out type, out width, out height);
        Check(type == "uint2", stage + " must be uint2; received " + type + ".");
        Check(width == expectedWidth && height == expectedHeight, stage + " has unexpected dimensions.");
    }

    private static void AssertValidOutput(HImage image, string stage)
    {
        using (var valid = image.Threshold(1.0, 65535.0))
            Check(valid.Area.D >= 100, stage + " did not produce valid corrected pixels.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
