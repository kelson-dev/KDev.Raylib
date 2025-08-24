using System;
using System.Numerics;
using System.Runtime.InteropServices;
using KDev.Raylib.types.native;

namespace KDev.Raylib.types;

public static unsafe partial class Raylib
{
    /// <summary>Initialize window and OpenGL context</summary>
    public static void InitWindow(int width, int height, string title)
    {
        using var str1 = title.ToUtf8Buffer();
        interop.Raylib.InitWindow(width, height, str1.AsPointer());
    }

    /// <summary>Set title for window (only PLATFORM_DESKTOP)</summary>
    public static void SetWindowTitle(string title)
    {
        using var str1 = title.ToUtf8Buffer();
        interop.Raylib.SetWindowTitle(str1.AsPointer());
    }

    /// <summary>Get the human-readable, UTF-8 encoded name of the specified monitor</summary>
    public static string GetMonitorName_(int monitor)
    {
        return Utf8StringUtils.GetUTF8String(interop.Raylib.GetMonitorName(monitor));
    }

    /// <summary>Get clipboard text content</summary>
    public static string GetClipboardText_()
    {
        return Utf8StringUtils.GetUTF8String(interop.Raylib.GetClipboardText());
    }

    /// <summary>Set clipboard text content</summary>
    public static void SetClipboardText(string text)
    {
        using var str1 = text.ToUtf8Buffer();
        interop.Raylib.SetClipboardText(str1.AsPointer());
    }

    /// <summary>Open URL with default system browser (if available)</summary>
    public static void OpenURL(string url)
    {
        using var str1 = url.ToUtf8Buffer();
        interop.Raylib.OpenURL(str1.AsPointer());
    }

    /// <summary>Set internal gamepad mappings (SDL_GameControllerDB)</summary>
    public static int SetGamepadMappings(string mappings)
    {
        using var str1 = mappings.ToUtf8Buffer();
        return interop.Raylib.SetGamepadMappings(str1.AsPointer());
    }

    /// <summary>Load shader from files and bind default locations</summary>
    public static Shader LoadShader(string vsFileName, string fsFileName)
    {
        using var str1 = vsFileName.ToAnsiBuffer();
        using var str2 = fsFileName.ToAnsiBuffer();
        return interop.Raylib.LoadShader(str1.AsPointer(), str2.AsPointer());
    }

    /// <summary>Load shader from code string and bind default locations</summary>
    public static Shader LoadShaderFromMemory(string vsCode, string fsCode)
    {
        using var str1 = vsCode.ToUtf8Buffer();
        using var str2 = fsCode.ToUtf8Buffer();
        return interop.Raylib.LoadShaderFromMemory(str1.AsPointer(), str2.AsPointer());
    }

    /// <summary>Get shader uniform location</summary>
    public static int GetShaderLocation(Shader shader, string uniformName)
    {
        using var str1 = uniformName.ToUtf8Buffer();
        return interop.Raylib.GetShaderLocation(shader, str1.AsPointer());
    }

    /// <summary>Get shader attribute location</summary>
    public static int GetShaderLocationAttrib(Shader shader, string attribName)
    {
        using var str1 = attribName.ToUtf8Buffer();
        return interop.Raylib.GetShaderLocationAttrib(shader, str1.AsPointer());
    }

    /// <summary>Takes a screenshot of current screen (saved a .png)</summary>
    public static void TakeScreenshot(string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        interop.Raylib.TakeScreenshot(str1.AsPointer());
    }

    /// <summary>Check file extension</summary>
    public static CBool IsFileExtension(string fileName, string ext)
    {
        using var str1 = fileName.ToAnsiBuffer();
        using var str2 = ext.ToAnsiBuffer();
        return interop.Raylib.IsFileExtension(str1.AsPointer(), str2.AsPointer());
    }

    /// <summary>Get file modification time (last write time)</summary>
    public static long GetFileModTime(string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.GetFileModTime(str1.AsPointer());
    }

    /// <summary>Load image from file into CPU memory (RAM)</summary>
    public static Image LoadImage(string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.LoadImage(str1.AsPointer());
    }

    /// <summary>Load image from RAW file data</summary>
    public static Image LoadImageRaw(string fileName, int width, int height, PixelFormat format, int headerSize)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.LoadImageRaw(str1.AsPointer(), width, height, format, headerSize);
    }

    /// <summary>Load image sequence from file (frames appended to image.data)</summary>
    public static Image LoadImageAnim(string fileName, out int frames)
    {
        using var str1 = fileName.ToAnsiBuffer();
        fixed (int* p = &frames)
        {
            return interop.Raylib.LoadImageAnim(str1.AsPointer(), p);
        }
    }

    /// <summary>
    /// Load image from managed memory, fileType refers to extension: i.e. "png"
    /// </summary>
    public static Image LoadImageFromMemory(string fileType, byte[] fileData)
    {
        using var fileTypeNative = fileType.ToAnsiBuffer();
        fixed (byte* fileDataNative = fileData)
        {
            Image image = interop.Raylib.LoadImageFromMemory(fileTypeNative.AsPointer(), fileDataNative, fileData.Length);
            return image;
        }
    }

    /// <summary>Export image data to file</summary>
    public static CBool ExportImage(Image image, string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.ExportImage(image, str1.AsPointer());
    }

    /// <summary>Export image as code file defining an array of bytes</summary>
    public static CBool ExportImageAsCode(Image image, string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.ExportImageAsCode(image, str1.AsPointer());
    }

    /// <summary>Show trace log messages (LOG_DEBUG, LOG_INFO, LOG_WARNING, LOG_ERROR)</summary>
    public static void TraceLog(TraceLogLevel logLevel, string text)
    {
        using var str1 = text.ToUtf8Buffer();
        interop.Raylib.TraceLog(logLevel, str1.AsPointer());
    }

    /// <summary>Set shader uniform value vector</summary>
    public static void SetShaderValueV<T>(
        Shader shader,
        int locIndex,
        T[] values,
        ShaderUniformDataType uniformType,
        int count
    ) where T : unmanaged
    {
        SetShaderValueV(shader, locIndex, (Span<T>)values, uniformType, count);
    }

    /// <summary>Set shader uniform value vector</summary>
    public static void SetShaderValueV<T>(
        Shader shader,
        int locIndex,
        Span<T> values,
        ShaderUniformDataType uniformType,
        int count
    ) where T : unmanaged
    {
        fixed (T* valuePtr = values)
        {
            interop.Raylib.SetShaderValueV(shader, locIndex, valuePtr, uniformType, count);
        }
    }

    /// <summary>Set shader uniform value</summary>
    public static void SetShaderValue<T>(Shader shader, int locIndex, T value, ShaderUniformDataType uniformType)
    where T : unmanaged
    {
        interop.Raylib.SetShaderValue(shader, locIndex, &value, uniformType);
    }

    /// <summary>Set shader uniform value</summary>
    public static void SetShaderValue<T>(
        Shader shader,
        int locIndex,
        T[] values,
        ShaderUniformDataType uniformType
    ) where T : unmanaged
    {
        SetShaderValue(shader, locIndex, (Span<T>)values, uniformType);
    }

    /// <summary>Set shader uniform value</summary>
    public static void SetShaderValue<T>(
        Shader shader,
        int locIndex,
        Span<T> values,
        ShaderUniformDataType uniformType
    ) where T : unmanaged
    {
        fixed (T* valuePtr = values)
        {
            interop.Raylib.SetShaderValue(shader, locIndex, valuePtr, uniformType);
        }
    }

    /// <summary>C++ style memory allocator</summary>
    public static T* New<T>(uint count) where T : unmanaged
    {
        return (T*)interop.Raylib.MemAlloc(count * (uint)sizeof(T));
    }

    /// <summary>Load file data as byte array (read)</summary>
    public static byte* LoadFileData(string fileName, ref int bytesRead)
    {
        using var str1 = fileName.ToAnsiBuffer();
        fixed (int* p = &bytesRead)
        {
            return interop.Raylib.LoadFileData(str1.AsPointer(), p);
        }
    }

    /// <summary>Get dropped files names (memory should be freed)</summary>
    public static string[] GetDroppedFiles()
    {
        var filePathList = interop.Raylib.LoadDroppedFiles();
        var files = new string[filePathList.Count];

        for (var i = 0; i < filePathList.Count; i++)
        {
            files[i] = Marshal.PtrToStringUTF8((IntPtr)filePathList.Paths[i]);
        }
        interop.Raylib.UnloadDroppedFiles(filePathList);

        return files;
    }

    /// <summary>Get gamepad internal name id</summary>
    public static string GetGamepadName_(int gamepad)
    {
        return Utf8StringUtils.GetUTF8String(interop.Raylib.GetGamepadName(gamepad));
    }

    /// <summary>Update camera position for selected mode</summary>
    public static void UpdateCamera(ref Camera3D camera, CameraMode mode)
    {
        fixed (Camera3D* c = &camera)
        {
            interop.Raylib.UpdateCamera(c, mode);
        }
    }

    /// <summary>Update camera movement/rotation</summary>
    public static void UpdateCameraPro(ref Camera3D camera, Vector3 movement, Vector3 rotation, float zoom)
    {
        fixed (Camera3D* c = &camera)
        {
            interop.Raylib.UpdateCameraPro(c, movement, rotation, zoom);
        }
    }

    /// <summary>Returns the cameras forward vector (normalized)</summary>
    public static Vector3 GetCameraForward(ref Camera3D camera)
    {
        fixed (Camera3D* c = &camera)
        {
            return interop.Raylib.GetCameraForward(c);
        }
    }

    /// <summary>
    /// Returns the cameras up vector (normalized)<br/>
    /// NOTE: The up vector might not be perpendicular to the forward vector
    /// </summary>
    public static Vector3 GetCameraUp(ref Camera3D camera)
    {
        fixed (Camera3D* c = &camera)
        {
            return interop.Raylib.GetCameraUp(c);
        }
    }

    /// <summary>Returns the cameras right vector (normalized)</summary>
    public static Vector3 GetCameraRight(ref Camera3D camera)
    {
        fixed (Camera3D* c = &camera)
        {
            return interop.Raylib.GetCameraRight(c);
        }
    }

    /// <summary>Moves the camera in its forward direction</summary>
    public static void CameraMoveForward(ref Camera3D camera, float distance, CBool moveInWorldPlane)
    {
        fixed (Camera3D* c = &camera)
        {
            interop.Raylib.CameraMoveForward(c, distance, moveInWorldPlane);
        }
    }

    /// <summary>Moves the camera in its up direction</summary>
    public static void CameraMoveUp(ref Camera3D camera, float distance)
    {
        fixed (Camera3D* c = &camera)
        {
            interop.Raylib.CameraMoveUp(c, distance);
        }
    }

    /// <summary>Moves the camera target in its current right direction</summary>
    public static void CameraMoveRight(ref Camera3D camera, float distance, CBool moveInWorldPlane)
    {
        fixed (Camera3D* c = &camera)
        {
            interop.Raylib.CameraMoveRight(c, distance, moveInWorldPlane);
        }
    }

    /// <summary>Moves the camera position closer/farther to/from the camera target</summary>
    public static void CameraMoveToTarget(ref Camera3D camera, float delta)
    {
        fixed (Camera3D* c = &camera)
        {
            interop.Raylib.CameraMoveToTarget(c, delta);
        }
    }

    /// <summary>
    /// Rotates the camera around its up vector<br/>
    /// If rotateAroundTarget is false, the camera rotates around its position
    /// </summary>
    public static void CameraYaw(ref Camera3D camera, float angle, CBool rotateAroundTarget)
    {
        fixed (Camera3D* c = &camera)
        {
            interop.Raylib.CameraYaw(c, angle, rotateAroundTarget);
        }
    }

    /// <summary>
    /// Rotates the camera around its right vector
    /// </summary>
    public static void CameraPitch(ref Camera3D camera,
        float angle,
        CBool lockView,
        CBool rotateAroundTarget,
        CBool rotateUp
        )
    {
        fixed (Camera3D* c = &camera)
        {
            interop.Raylib.CameraPitch(c, angle, lockView, rotateAroundTarget, rotateUp);
        }
    }

    /// <summary>Rotates the camera around its forward vector</summary>
    public static void CameraRoll(ref Camera3D camera, float angle)
    {
        fixed (Camera3D* c = &camera)
        {
            interop.Raylib.CameraRoll(c, angle);
        }
    }

    /// <summary>Returns the camera view matrix</summary>
    public static Matrix4x4 GetCameraViewMatrix(ref Camera3D camera)
    {
        fixed (Camera3D* c = &camera)
        {
            return interop.Raylib.GetCameraViewMatrix(c);
        }
    }

    /// <summary>Returns the camera projection matrix</summary>
    public static Matrix4x4 GetCameraProjectionMatrix(ref Camera3D camera, float aspect)
    {
        fixed (Camera3D* c = &camera)
        {
            return interop.Raylib.GetCameraProjectionMatrix(c, aspect);
        }
    }

    /// <summary>
    /// Check the collision between two lines defined by two points each, returns collision point by reference
    /// </summary>
    public static CBool CheckCollisionLines(
        Vector2 startPos1,
        Vector2 endPos1,
        Vector2 startPos2,
        Vector2 endPos2,
        ref Vector2 collisionPoint
    )
    {
        fixed (Vector2* p = &collisionPoint)
        {
            return interop.Raylib.CheckCollisionLines(startPos1, endPos1, startPos2, endPos2, p);
        }
    }

    public static CBool CheckCollisionPointPoly(Vector2 point, Vector2[] points)
    {
        fixed (Vector2* p = points)
        {
            return interop.Raylib.CheckCollisionPointPoly(point, p, points.Length);
        }
    }

    /// <summary>Generate image: grayscale image from text data</summary>
    public static Image GenImageText(int width, int height, string text)
    {
        using var str1 = text.ToUtf8Buffer();
        return interop.Raylib.GenImageText(width, height, str1.AsPointer());
    }

    /// <summary>Create an image from text (default font)</summary>
    public static Image ImageText(string text, int fontSize, Color color)
    {
        using var str1 = text.ToUtf8Buffer();
        return interop.Raylib.ImageText(str1.AsPointer(), fontSize, color);
    }

    /// <summary>Create an image from text (custom sprite font)</summary>
    public static Image ImageTextEx(Font font, string text, float fontSize, float spacing, Color tint)
    {
        using var str1 = text.ToUtf8Buffer();
        return interop.Raylib.ImageTextEx(font, str1.AsPointer(), fontSize, spacing, tint);
    }

    /// <summary>Convert image to POT (power-of-two)</summary>
    public static void ImageToPOT(ref Image image, Color fill)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageToPOT(p, fill);
        }
    }

    /// <summary>Convert image data to desired format</summary>
    public static void ImageFormat(ref Image image, PixelFormat newFormat)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageFormat(p, newFormat);
        }
    }

    /// <summary>Apply alpha mask to image</summary>
    public static void ImageAlphaMask(ref Image image, Image alphaMask)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageAlphaMask(p, alphaMask);
        }
    }

    /// <summary>Clear alpha channel to desired color</summary>
    public static void ImageAlphaClear(ref Image image, Color color, float threshold)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageAlphaClear(p, color, threshold);
        }
    }

    /// <summary>Crop image depending on alpha value</summary>
    public static void ImageAlphaCrop(ref Image image, float threshold)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageAlphaCrop(p, threshold);
        }
    }

    /// <summary>Premultiply alpha channel</summary>
    public static void ImageAlphaPremultiply(ref Image image)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageAlphaPremultiply(p);
        }
    }

    /// <summary>Apply Gaussian blur using a box blur approximation</summary>
    public static void ImageBlurGaussian(ref Image image, int blurSize)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageBlurGaussian(p, blurSize);
        }
    }

    /// <summary>Apply custom square convolution kernel to image</summary>
    public static void ImageKernelConvolution(ref Image image, float[] kernel)
    {
        fixed (Image* imagePtr = &image)
        {
            fixed (float* kernelPtr = kernel)
            {
                interop.Raylib.ImageKernelConvolution(imagePtr, kernelPtr, kernel.Length);
            }
        }
    }

    /// <summary>Crop an image to a defined rectangle</summary>
    public static void ImageCrop(ref Image image, Rectangle crop)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageCrop(p, crop);
        }
    }

    /// <summary>Resize image (Bicubic scaling algorithm)</summary>
    public static void ImageResize(ref Image image, int newWidth, int newHeight)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageResize(p, newWidth, newHeight);
        }
    }

    /// <summary>Resize image (Nearest-Neighbor scaling algorithm)</summary>
    public static void ImageResizeNN(ref Image image, int newWidth, int newHeight)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageResizeNN(p, newWidth, newHeight);
        }
    }

    /// <summary>Resize canvas and fill with color</summary>
    public static void ImageResizeCanvas(
        ref Image image,
        int newWidth,
        int newHeight,
        int offsetX,
        int offsetY,
        Color color
    )
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageResizeCanvas(p, newWidth, newHeight, offsetX, offsetY, color);
        }
    }

    /// <summary>Generate all mipmap levels for a provided image</summary>
    public static void ImageMipmaps(ref Image image)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageMipmaps(p);
        }
    }

    /// <summary>Dither image data to 16bpp or lower (Floyd-Steinberg dithering)</summary>
    public static void ImageDither(ref Image image, int rBpp, int gBpp, int bBpp, int aBpp)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageDither(p, rBpp, gBpp, bBpp, aBpp);
        }
    }

    /// <summary>Flip image vertically</summary>
    public static void ImageFlipVertical(ref Image image)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageFlipVertical(p);
        }
    }

    /// <summary>Flip image horizontally</summary>
    public static void ImageFlipHorizontal(ref Image image)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageFlipHorizontal(p);
        }
    }

    /// <summary>Rotate image by input angle in degrees (-359 to 359)</summary>
    public static void ImageRotate(ref Image image, int degrees)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageRotate(p, degrees);
        }
    }

    /// <summary>Rotate image clockwise 90deg</summary>
    public static void ImageRotateCW(ref Image image)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageRotateCW(p);
        }
    }

    /// <summary>Rotate image counter-clockwise 90deg</summary>
    public static void ImageRotateCCW(ref Image image)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageRotateCCW(p);
        }
    }

    /// <summary>Modify image color: tint</summary>
    public static void ImageColorTint(ref Image image, Color color)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageColorTint(p, color);
        }
    }

    /// <summary>Modify image color: invert</summary>
    public static void ImageColorInvert(ref Image image)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageColorInvert(p);
        }
    }

    /// <summary>Modify image color: grayscale</summary>
    public static void ImageColorGrayscale(ref Image image)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageColorGrayscale(p);
        }
    }

    /// <summary>Modify image color: contrast (-100 to 100)</summary>
    public static void ImageColorContrast(ref Image image, float contrast)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageColorContrast(p, contrast);
        }
    }

    /// <summary>Modify image color: brightness (-255 to 255)</summary>
    public static void ImageColorBrightness(ref Image image, int brightness)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageColorBrightness(p, brightness);
        }
    }

    /// <summary>Modify image color: replace color</summary>
    public static void ImageColorReplace(ref Image image, Color color, Color replace)
    {
        fixed (Image* p = &image)
        {
            interop.Raylib.ImageColorReplace(p, color, replace);
        }
    }

    /// <summary>Clear image background with given color</summary>
    public static void ImageClearBackground(ref Image dst, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageClearBackground(p, color);
        }
    }

    /// <summary>Draw pixel within an image</summary>
    public static void ImageDrawPixel(ref Image dst, int posX, int posY, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawPixel(p, posX, posY, color);
        }
    }

    /// <summary>Draw pixel within an image (Vector version)</summary>
    public static void ImageDrawPixelV(ref Image dst, Vector2 position, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawPixelV(p, position, color);
        }
    }

    /// <summary>Draw line within an image</summary>
    public static void ImageDrawLine(
        ref Image dst,
        int startPosX,
        int startPosY,
        int endPosX,
        int endPosY,
        Color color
    )
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawLine(p, startPosX, startPosY, endPosX, endPosY, color);
        }
    }

    /// <summary>Draw line within an image (Vector version)</summary>
    public static void ImageDrawLineV(ref Image dst, Vector2 start, Vector2 end, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawLineV(p, start, end, color);
        }
    }

    /// <summary>Draw a line defining thickness within an image</summary>
    public static void ImageDrawLineEx(ref Image dst, Vector2 start, Vector2 end, int thick, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawLineEx(p, start, end, thick, color);
        }
    }

    /// <summary>Draw circle within an image</summary>
    public static void ImageDrawCircle(ref Image dst, int centerX, int centerY, int radius, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawCircle(p, centerX, centerY, radius, color);
        }
    }

    /// <summary>Draw circle within an image (Vector version)</summary>
    public static void ImageDrawCircleV(ref Image dst, Vector2 center, int radius, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawCircleV(p, center, radius, color);
        }
    }

    /// <summary>Draw rectangle within an image</summary>
    public static void ImageDrawRectangle(ref Image dst, int posX, int posY, int width, int height, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawRectangle(p, posX, posY, width, height, color);
        }
    }

    /// <summary>Draw rectangle within an image (Vector version)</summary>
    public static void ImageDrawRectangleV(ref Image dst, Vector2 position, Vector2 size, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawRectangleV(p, position, size, color);
        }
    }

    /// <summary>Draw rectangle within an image</summary>
    public static void ImageDrawRectangleRec(ref Image dst, Rectangle rec, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawRectangleRec(p, rec, color);
        }
    }

    /// <summary>Draw rectangle lines within an image</summary>
    public static void ImageDrawRectangleLines(ref Image dst, Rectangle rec, int thick, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawRectangleLines(p, rec, thick, color);
        }
    }

    /// <summary>Draw triangle within an image</summary>
    public static void ImageDrawTriangle(ref Image dst, Vector2 v1, Vector2 v2, Vector2 v3, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawTriangle(p, v1, v2, v3, color);
        }
    }

    /// <summary>Draw triangle with interpolated colors within an image</summary>
    public static void ImageDrawTriangleEx(ref Image dst, Vector2 v1, Vector2 v2, Vector2 v3, Color c1, Color c2, Color c3)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawTriangleEx(p, v1, v2, v3, c1, c2, c3);
        }
    }

    /// <summary>Draw triangle outline within an image</summary>
    public static void ImageDrawTriangleLines(ref Image dst, Vector2 v1, Vector2 v2, Vector2 v3, Color color)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawTriangleLines(p, v1, v2, v3, color);
        }
    }

    /// <summary>Draw a triangle fan defined by points within an image (first vertex is the center)</summary>
    public static void ImageDrawTriangleFan(ref Image dst, Vector2[] points, Color color)
    {
        fixed (Image* imagePtr = &dst)
        {
            fixed (Vector2* vec2Ptr = points)
            {
                interop.Raylib.ImageDrawTriangleFan(imagePtr, vec2Ptr, points.Length, color);
            }
        }
    }

    /// <summary>Draw a triangle strip defined by points within an image</summary>
    public static void ImageDrawTriangleStrip(ref Image dst, Vector2[] points, Color color)
    {
        fixed (Image* imagePtr = &dst)
        {
            fixed (Vector2* vec2Ptr = points)
            {
                interop.Raylib.ImageDrawTriangleStrip(imagePtr, vec2Ptr, points.Length, color);
            }
        }
    }

    /// <summary>Draw a source image within a destination image (tint applied to source)</summary>
    public static void ImageDraw(ref Image dst, Image src, Rectangle srcRec, Rectangle dstRec, Color tint)
    {
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDraw(p, src, srcRec, dstRec, tint);
        }
    }

    /// <summary>Draw text (using default font) within an image (destination)</summary>
    public static void ImageDrawText(ref Image dst, string text, int x, int y, int fontSize, Color color)
    {
        using var str1 = text.ToUtf8Buffer();
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawText(p, str1.AsPointer(), x, y, fontSize, color);
        }
    }

    /// <summary>Draw text (custom sprite font) within an image (destination)</summary>
    public static void ImageDrawTextEx(
        ref Image dst,
        Font font,
        string text,
        Vector2 position,
        int fontSize,
        float spacing,
        Color color
    )
    {
        using var str1 = text.ToUtf8Buffer();
        fixed (Image* p = &dst)
        {
            interop.Raylib.ImageDrawTextEx(p, font, str1.AsPointer(), position, fontSize, spacing, color);
        }
    }

    /// <summary>Load texture from file into GPU memory (VRAM)</summary>
    public static Texture2D LoadTexture(string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.LoadTexture(str1.AsPointer());
    }

    /// <summary>Update GPU texture with new data</summary>
    public static void UpdateTexture<T>(Texture2D texture, T[] pixels) where T : unmanaged
    {
        UpdateTexture(texture, (ReadOnlySpan<T>)pixels);
    }

    /// <summary>Update GPU texture with new data</summary>
    public static void UpdateTexture<T>(Texture2D texture, ReadOnlySpan<T> pixels) where T : unmanaged
    {
        fixed (void* pixelPtr = pixels)
        {
            interop.Raylib.UpdateTexture(texture, pixelPtr);
        }
    }

    /// <summary>Update GPU texture rectangle with new data</summary>
    public static void UpdateTextureRec<T>(Texture2D texture, Rectangle rec, T[] pixels) where T : unmanaged
    {
        UpdateTextureRec(texture, rec, (ReadOnlySpan<T>)pixels);
    }

    /// <summary>Update GPU texture rectangle with new data</summary>
    public static void UpdateTextureRec<T>(Texture2D texture, Rectangle rec, ReadOnlySpan<T> pixels) where T : unmanaged
    {
        fixed (void* pixelPtr = pixels)
        {
            interop.Raylib.UpdateTextureRec(texture, rec, pixelPtr);
        }
    }

    /// <summary>Generate GPU mipmaps for a texture</summary>
    public static void GenTextureMipmaps(ref Texture2D texture)
    {
        fixed (Texture2D* p = &texture)
        {
            interop.Raylib.GenTextureMipmaps(p);
        }
    }

    /// <summary>Load font from file into GPU memory (VRAM)</summary>
    public static Font LoadFont(string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.LoadFont(str1.AsPointer());
    }

    /// <summary>
    /// Load font from file with extended parameters, use NULL for codepoints and 0 for codepointCount to load
    /// the default character set, font size is provided in pixels height
    /// </summary>
    public static Font LoadFontEx(string fileName, int fontSize, int[] codepoints, int codepointCount)
    {
        using var str1 = fileName.ToAnsiBuffer();
        fixed (int* p = codepoints)
        {
            return interop.Raylib.LoadFontEx(str1.AsPointer(), fontSize, p, codepointCount);
        }
    }

    /// <summary>
    /// Load font from managed memory, fileType refers to extension: i.e. "ttf"
    /// </summary>
    public static Font LoadFontFromMemory(
        string fileType,
        byte[] fileData,
        int fontSize,
        int[] codepoints,
        int codepointCount
    )
    {
        using var fileTypeNative = fileType.ToAnsiBuffer();
        fixed (byte* fileDataNative = fileData)
        {
            fixed (int* fontCharsNative = codepoints)
            {
                Font font = interop.Raylib.LoadFontFromMemory(
                    fileTypeNative.AsPointer(),
                    fileDataNative,
                    fileData.Length,
                    fontSize,
                    fontCharsNative,
                    codepointCount
                );

                return font;
            }
        }
    }

    /// <summary>Upload vertex data into GPU and provided VAO/VBO ids</summary>
    public static void UploadMesh(ref Mesh mesh, CBool dynamic)
    {
        fixed (Mesh* p = &mesh)
        {
            interop.Raylib.UploadMesh(p, dynamic);
        }
    }

    /// <summary> Update mesh vertex data in GPU for a specific buffer index </summary>
    public static void UpdateMeshBuffer<T>(Mesh mesh, int index, ReadOnlySpan<T> data, int offset) where T : unmanaged
    {
        fixed (void* dataPtr = data)
        {
            interop.Raylib.UpdateMeshBuffer(mesh, index, dataPtr, data.Length * sizeof(T), offset);
        }
    }

    /// <summary>Set texture for a material map type (MAP_DIFFUSE, MAP_SPECULAR...)</summary>
    public static void SetMaterialTexture(ref Material material, MaterialMapIndex mapType, Texture2D texture)
    {
        fixed (Material* p = &material)
        {
            interop.Raylib.SetMaterialTexture(p, mapType, texture);
        }
    }

    /// <summary>Set material for a mesh</summary>
    public static void SetModelMeshMaterial(ref Model model, int meshId, int materialId)
    {
        fixed (Model* p = &model)
        {
            interop.Raylib.SetModelMeshMaterial(p, meshId, materialId);
        }
    }

    /// <summary>Load model animations from file</summary>
    public static ModelAnimation* LoadModelAnimations(string fileName, ref int animCount)
    {
        using var str1 = fileName.ToAnsiBuffer();
        fixed (int* p = &animCount)
        {
            return interop.Raylib.LoadModelAnimations(str1.AsPointer(), p);
        }
    }

    /// <summary>Compute mesh tangents</summary>
    public static void GenMeshTangents(ref Mesh mesh)
    {
        fixed (Mesh* p = &mesh)
        {
            interop.Raylib.GenMeshTangents(p);
        }
    }

    /// <summary>Convert wave data to desired format</summary>
    public static void WaveFormat(ref Wave wave, int sampleRate, int sampleSize, int channels)
    {
        fixed (Wave* p = &wave)
        {
            interop.Raylib.WaveFormat(p, sampleRate, sampleSize, channels);
        }
    }

    /// <summary>Crop a wave to defined frames range</summary>
    public static void WaveCrop(ref Wave wave, int initFrame, int finalFrame)
    {
        fixed (Wave* p = &wave)
        {
            interop.Raylib.WaveCrop(p, initFrame, finalFrame);
        }
    }

    /// <summary>Draw lines sequence</summary>
    public static void DrawLineStrip(Vector2[] points, int pointCount, Color color)
    {
        fixed (Vector2* p = points)
        {
            interop.Raylib.DrawLineStrip(p, pointCount, color);
        }
    }

    /// <summary>Draw a triangle fan defined by points (first vertex is the center)</summary>
    public static void DrawTriangleFan(Vector2[] points, int pointCount, Color color)
    {
        fixed (Vector2* p = points)
        {
            interop.Raylib.DrawTriangleFan(p, pointCount, color);
        }
    }

    /// <summary>Draw a triangle strip defined by points</summary>
    public static void DrawTriangleStrip(Vector2[] points, int pointCount, Color color)
    {
        fixed (Vector2* p = points)
        {
            interop.Raylib.DrawTriangleStrip(p, pointCount, color);
        }
    }

    /// <summary>Draw spline: Linear, minimum 2 points</summary>
    public static void DrawSplineLinear(Vector2[] points, int pointCount, float thick, Color color)
    {
        fixed (Vector2* p = points)
        {
            interop.Raylib.DrawSplineLinear(p, pointCount, thick, color);
        }
    }

    /// <summary>Draw spline: B-Spline, minimum 4 points</summary>
    public static void DrawSplineBasis(Vector2[] points, int pointCount, float thick, Color color)
    {
        fixed (Vector2* p = points)
        {
            interop.Raylib.DrawSplineBasis(p, pointCount, thick, color);
        }
    }

    /// <summary>Draw spline: Catmull-Rom, minimum 4 points</summary>
    public static void DrawSplineCatmullRom(Vector2[] points, int pointCount, float thick, Color color)
    {
        fixed (Vector2* p = points)
        {
            interop.Raylib.DrawSplineCatmullRom(p, pointCount, thick, color);
        }
    }

    /// <summary>Draw spline: Quadratic Bezier, minimum 3 points (1 control point): [p1, c2, p3, c4...]</summary>
    public static void DrawSplineBezierQuadratic(Vector2[] points, int pointCount, float thick, Color color)
    {
        fixed (Vector2* p = points)
        {
            interop.Raylib.DrawSplineBezierQuadratic(p, pointCount, thick, color);
        }
    }

    /// <summary>Draw spline: Cubic Bezier, minimum 4 points (2 control points): [p1, c2, c3, p4, c5, c6...]</summary>
    public static void DrawSplineBezierCubic(Vector2[] points, int pointCount, float thick, Color color)
    {
        fixed (Vector2* p = points)
        {
            interop.Raylib.DrawSplineBezierCubic(p, pointCount, thick, color);
        }
    }

    /// <summary>Draw text (using default font)</summary>
    public static void DrawText(string text, int posX, int posY, int fontSize, Color color)
    {
        using var str1 = text.ToUtf8Buffer();
        interop.Raylib.DrawText(str1.AsPointer(), posX, posY, fontSize, color);
    }

    /// <summary>Draw text using font and additional parameters</summary>
    public static void DrawTextEx(
        Font font,
        string text,
        Vector2 position,
        float fontSize,
        float spacing,
        Color tint
    )
    {
        using var str1 = text.ToUtf8Buffer();
        interop.Raylib.DrawTextEx(font, str1.AsPointer(), position, fontSize, spacing, tint);
    }

    /// <summary>Draw text using Font and pro parameters (rotation)</summary>
    public static void DrawTextPro(
        Font font,
        string text,
        Vector2 position,
        Vector2 origin,
        float rotation,
        float fontSize,
        float spacing,
        Color tint
    )
    {
        using var str1 = text.ToUtf8Buffer();
        interop.Raylib.DrawTextPro(font, str1.AsPointer(), position, origin, rotation, fontSize, spacing, tint);
    }

    /// <summary>Measure string width for default font</summary>
    public static int MeasureText(string text, int fontSize)
    {
        using var str1 = text.ToUtf8Buffer();
        return interop.Raylib.MeasureText(str1.AsPointer(), fontSize);
    }

    /// <summary>Measure string size for Font</summary>
    public static Vector2 MeasureTextEx(Font font, string text, float fontSize, float spacing)
    {
        using var str1 = text.ToUtf8Buffer();
        return interop.Raylib.MeasureTextEx(font, str1.AsPointer(), fontSize, spacing);
    }

    /// <summary>Get all codepoints in a string, codepoints count returned by parameters</summary>
    public static int[] LoadCodepoints(string text, ref int count)
    {
        using var str1 = text.ToUtf8Buffer();
        fixed (int* c = &count)
        {
            var pointsPtr = interop.Raylib.LoadCodepoints(str1.AsPointer(), c);
            var codepoints = new ReadOnlySpan<int>(pointsPtr, count).ToArray();
            interop.Raylib.UnloadCodepoints(pointsPtr);
            return codepoints;
        }
    }

    /// <summary>Get total number of codepoints in a UTF8 encoded string</summary>
    public static int GetCodepointCount(string text)
    {
        using var str1 = text.ToUtf8Buffer();
        return interop.Raylib.GetCodepointCount(str1.AsPointer());
    }

    /// <summary>Get next codepoint in a UTF-8 encoded string, 0x3f('?') is returned on failure</summary>
    public static int GetCodepoint(string text, ref int codepointSize)
    {
        using var str1 = text.ToUtf8Buffer();
        fixed (int* p = &codepointSize)
        {
            return interop.Raylib.GetCodepoint(str1.AsPointer(), p);
        }
    }

    /// <summary>Encode one codepoint into UTF-8 byte array (array length returned as parameter)</summary>
    public static string CodepointToUTF8(int codepoint, ref int utf8Size)
    {
        fixed (int* l1 = &utf8Size)
        {
            var ptr = interop.Raylib.CodepointToUTF8(codepoint, l1);
            return Utf8StringUtils.GetUTF8String(ptr);
        }
    }

    /// <summary>Load UTF-8 text encoded from codepoints array</summary>
    public static string LoadUTF8(int[] codepoints, int length)
    {
        fixed (int* c1 = codepoints)
        {
            var ptr = interop.Raylib.LoadUTF8(c1, length);
            var text = Utf8StringUtils.GetUTF8String(ptr);
            interop.Raylib.MemFree(ptr);
            return text;
        }
    }

    /// <summary>Draw a model (with texture if set)</summary>
    public static Model LoadModel(string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.LoadModel(str1.AsPointer());
    }

    /// <summary>Export mesh data to file, returns true on success</summary>
    public static CBool ExportMesh(Mesh mesh, string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.ExportMesh(mesh, str1.AsPointer());
    }

    /// <summary>Export mesh as code file (.h) defining multiple arrays of vertex attributes</summary>
    public static CBool ExportMeshAsCode(Mesh mesh, string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.ExportMeshAsCode(mesh, str1.AsPointer());
    }

    /// <summary>Draw a triangle strip defined by points</summary>
    public static void DrawTriangleStrip3D(Vector3[] points, int pointCount, Color color)
    {
        fixed (Vector3* p = points)
        {
            interop.Raylib.DrawTriangleStrip3D(p, pointCount, color);
        }
    }

    /// <summary>Draw multiple mesh instances with material and different transforms</summary>
    public static void DrawMeshInstanced(Mesh mesh, Material material, Matrix4x4[] transforms, int instances)
    {
        fixed (Matrix4x4* p = transforms)
        {
            interop.Raylib.DrawMeshInstanced(mesh, material, p, instances);
        }
    }

    /// <summary>Load wave data from file</summary>
    public static Wave LoadWave(string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.LoadWave(str1.AsPointer());
    }

    /// <summary>
    /// Load wave from managed memory, fileType refers to extension: i.e. "wav"
    /// </summary>
    public static Wave LoadWaveFromMemory(
        string fileType,
        byte[] fileData
    )
    {
        using var fileTypeNative = fileType.ToAnsiBuffer();

        fixed (byte* fileDataNative = fileData)
        {
            Wave wave = interop.Raylib.LoadWaveFromMemory(
                fileTypeNative.AsPointer(),
                fileDataNative,
                fileData.Length
            );

            return wave;
        }
    }

    /// <summary>Load sound from file</summary>
    public static Sound LoadSound(string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.LoadSound(str1.AsPointer());
    }

    /// <summary>Export wave data to file</summary>
    public static CBool ExportWave(Wave wave, string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.ExportWave(wave, str1.AsPointer());
    }

    /// <summary>Export wave sample data to code (.h)</summary>
    public static CBool ExportWaveAsCode(Wave wave, string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.ExportWaveAsCode(wave, str1.AsPointer());
    }

    /// <summary>Load music stream from file</summary>
    public static Music LoadMusicStream(string fileName)
    {
        using var str1 = fileName.ToAnsiBuffer();
        return interop.Raylib.LoadMusicStream(str1.AsPointer());
    }

    /// <summary>
    /// Load music stream from managed memory, fileType refers to extension: i.e. ".wav"
    /// </summary>
    public static Music LoadMusicStreamFromMemory(
        string fileType,
        byte[] fileData
    )
    {
        using var fileTypeNative = fileType.ToAnsiBuffer();

        fixed (byte* fileDataNative = fileData)
        {
            Music music = interop.Raylib.LoadMusicStreamFromMemory(
                fileTypeNative.AsPointer(),
                fileDataNative,
                fileData.Length
            );

            return music;
        }
    }

    /// <summary>
    /// Attach audio stream processor to the entire audio pipeline
    /// </summary>
    public static void AttachAudioMixedProcessor(AudioCallback<float> processor)
    {
        if (AudioMixed.Callback == null)
        {
            AudioMixed.Callback = processor;
            interop.Raylib.AttachAudioMixedProcessor(&AudioMixed.Processor);
        }
    }

    /// <summary>
    /// Detach audio stream processor from the entire audio pipeline
    /// </summary>
    public static void DetachAudioMixedProcessor(AudioCallback<float> processor)
    {
        if (AudioMixed.Callback == processor)
        {
            interop.Raylib.DetachAudioMixedProcessor(&AudioMixed.Processor);
            AudioMixed.Callback = null;
        }
    }

    public static string SubText(this string input, int position, int length)
    {
        return input.Substring(position, Math.Min(length, input.Length));
    }

    public static Material GetMaterial(ref Model model, int materialIndex)
    {
        return model.Materials[materialIndex];
    }

    public static Texture2D GetMaterialTexture(ref Model model, int materialIndex, MaterialMapIndex mapIndex)
    {
        return model.Materials[materialIndex].Maps[(int)mapIndex].Texture;
    }

    public static void SetMaterialTexture(
        ref Model model,
        int materialIndex,
        MaterialMapIndex mapIndex,
        ref Texture2D texture
    )
    {
        interop.Raylib.SetMaterialTexture(&model.Materials[materialIndex], mapIndex, texture);
    }

    public static void SetMaterialShader(ref Model model, int materialIndex, ref Shader shader)
    {
        model.Materials[materialIndex].Shader = shader;
    }

    /// <summary>Get a ray trace from mouse position</summary>
    [Obsolete("This method is obsolete. Call GetScreenToWorldRay instead.")]
    public static Ray GetMouseRay(Vector2 mousePosition, Camera3D camera)
    {
        return interop.Raylib.GetScreenToWorldRay(mousePosition, camera);
    }

    /// <summary>Load automation events list from file, NULL for empty list, capacity = MAX_AUTOMATION_EVENTS</summary>
    public static AutomationEventList LoadAutomationEventList(string fileName)
    {
        using var str1 = fileName.ToUtf8Buffer();
        return interop.Raylib.LoadAutomationEventList(str1.AsPointer());
    }

    /// <summary>Export automation events list as text file</summary>
    public static CBool ExportAutomationEventList(AutomationEventList list, string fileName)
    {
        using var str1 = fileName.ToUtf8Buffer();
        return interop.Raylib.ExportAutomationEventList(list, str1.AsPointer());
    }

    /// <summary>Set automation event list to record to</summary>
    public static void SetAutomationEventList(ref AutomationEventList list)
    {
        fixed (AutomationEventList* p = &list)
        {
            interop.Raylib.SetAutomationEventList(p);
        }
    }
}
