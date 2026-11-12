#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Put this file inside an "Editor" folder.
/// </summary>
[CustomPropertyDrawer(typeof(SpritePreviewAttribute))]
public class SpritePreviewDrawer : PropertyDrawer
{
    private const float Padding = 4f;

    private SpritePreviewAttribute Attr => (SpritePreviewAttribute)attribute;

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float fieldHeight = EditorGUIUtility.singleLineHeight;

        if (!IsSpriteProperty(property))
            return fieldHeight + EditorGUIUtility.standardVerticalSpacing + fieldHeight * 2f; // help box

        var sprite = property.objectReferenceValue as Sprite;
        if (sprite == null)
            return fieldHeight;

        return fieldHeight + Padding + GetPreviewSize(sprite, GetAvailableWidth()).y + Padding;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var fieldRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);

        if (!IsSpriteProperty(property))
        {
            EditorGUI.PropertyField(fieldRect, property, label);
            var helpRect = new Rect(position.x,
                fieldRect.yMax + EditorGUIUtility.standardVerticalSpacing,
                position.width,
                EditorGUIUtility.singleLineHeight * 2f);
            EditorGUI.HelpBox(helpRect, "[SpritePreview] can only be used on Sprite fields.", MessageType.Warning);
            return;
        }

        EditorGUI.BeginProperty(position, label, property);

        EditorGUI.BeginChangeCheck();
        var newSprite = (Sprite)EditorGUI.ObjectField(fieldRect, label, property.objectReferenceValue, typeof(Sprite), false);
        if (EditorGUI.EndChangeCheck())
            property.objectReferenceValue = newSprite;

        var sprite = property.objectReferenceValue as Sprite;
        if (sprite != null && sprite.texture != null)
        {
            var area = new Rect(position.x, fieldRect.yMax + Padding, position.width, position.height - fieldRect.height - Padding * 2f);
            DrawSprite(area, sprite);
        }

        EditorGUI.EndProperty();
    }

    private void DrawSprite(Rect area, Sprite sprite)
    {
        Vector2 size = GetPreviewSize(sprite, area.width);

        // Center horizontally inside the area (aligned to the value column feels odd for big previews).
        var previewRect = new Rect(
            area.x + (area.width - size.x) * 0.5f,
            area.y,
            size.x,
            size.y);

        // Background so transparent sprites are readable.
        EditorGUI.DrawRect(previewRect, new Color(0.15f, 0.15f, 0.15f, 1f));

        // Use the sprite's rect inside its (possibly atlased) texture.
        Texture2D tex = sprite.texture;
        Rect r = sprite.textureRect;
        var uv = new Rect(r.x / tex.width, r.y / tex.height, r.width / tex.width, r.height / tex.height);

        GUI.DrawTextureWithTexCoords(previewRect, tex, uv, true);
    }

    /// <summary>Fits the sprite into max width/height while preserving aspect ratio.</summary>
    private Vector2 GetPreviewSize(Sprite sprite, float availableWidth)
    {
        float spriteW = Mathf.Max(1f, sprite.rect.width);
        float spriteH = Mathf.Max(1f, sprite.rect.height);

        float maxW = Attr.MaxWidth > 0f ? Mathf.Min(Attr.MaxWidth, availableWidth) : availableWidth;
        float maxH = Attr.MaxHeight;

        float scale = Mathf.Min(maxW / spriteW, maxH / spriteH);
        return new Vector2(spriteW * scale, spriteH * scale);
    }

    private static float GetAvailableWidth()
    {
        // GetPropertyHeight has no Rect, so approximate the inspector content width.
        // OnGUI re-fits using the real width, so a small error only affects spare space.
        return Mathf.Max(32f, EditorGUIUtility.currentViewWidth - 24f - EditorGUI.indentLevel * 15f);
    }

    private static bool IsSpriteProperty(SerializedProperty property)
    {
        return property.propertyType == SerializedPropertyType.ObjectReference
               && (property.objectReferenceValue == null
                   ? IsSpriteFieldType(property)
                   : property.objectReferenceValue is Sprite);
    }

    private static bool IsSpriteFieldType(SerializedProperty property)
    {
        // Type string for object references looks like "PPtr<Sprite>".
        return property.type == "PPtr<Sprite>";
    }
}
#endif
