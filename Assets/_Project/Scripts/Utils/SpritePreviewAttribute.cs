using UnityEngine;

/// <summary>
/// Draws a preview of the Sprite field in the inspector, preserving aspect ratio.
/// Usage: [SpritePreview] public Sprite icon;
///        [SpritePreview(96)] public Sprite portrait;
/// Put this file anywhere OUTSIDE an Editor folder.
/// </summary>
public class SpritePreviewAttribute : PropertyAttribute
{
    public readonly float MaxHeight;
    public readonly float MaxWidth;

    /// <param name="maxHeight">Maximum preview height in pixels.</param>
    /// <param name="maxWidth">Maximum preview width in pixels (0 = use available inspector width).</param>
    public SpritePreviewAttribute(float maxHeight = 128f, float maxWidth = 0f)
    {
        MaxHeight = maxHeight;
        MaxWidth = maxWidth;
    }
}
