// Place this file inside a folder named "Editor" anywhere in your Assets
// (e.g. Assets/Scripts/Editor/BoardInfluenceZoneDrawer.cs).

using System;
using System.Collections;
using System.Reflection;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(BoardInfluenceZone))]
public class BoardInfluenceZoneDrawer : PropertyDrawer
{
    private const float CellSize = 18f;
    private const float CellSpacing = 2f;
    private const float RowHeight = 18f;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        SerializedProperty widthProp = property.FindPropertyRelative("width");
        SerializedProperty heightProp = property.FindPropertyRelative("height");
        SerializedProperty flatMapProp = property.FindPropertyRelative("flatMap");

        Rect foldoutRect = new Rect(position.x, position.y, position.width, RowHeight);
        property.isExpanded = EditorGUI.Foldout(foldoutRect, property.isExpanded, label, true);

        if (!property.isExpanded)
        {
            EditorGUI.EndProperty();
            return;
        }

        EditorGUI.indentLevel++;

        float y = foldoutRect.y + RowHeight + 2f;
        int width = widthProp.intValue;
        int height = heightProp.intValue;

        Rect widthRect = new Rect(position.x, y, position.width * 0.5f - 2f, RowHeight);
        Rect heightRect = new Rect(position.x + position.width * 0.5f + 2f, y, position.width * 0.5f - 2f, RowHeight);

        EditorGUI.BeginChangeCheck();
        int newWidth = Mathf.Max(0, EditorGUI.IntField(widthRect, "Width", width));
        int newHeight = Mathf.Max(0, EditorGUI.IntField(heightRect, "Height", height));
        if (EditorGUI.EndChangeCheck() && (newWidth != width || newHeight != height))
        {
            ResizeMap(property, newWidth, newHeight);
            width = newWidth;
            height = newHeight;
            // Refresh local references after the underlying arrays changed size.
            flatMapProp = property.FindPropertyRelative("flatMap");
        }

        y += RowHeight + 4f;

        if (width <= 0 || height <= 0)
        {
            EditorGUI.indentLevel--;
            EditorGUI.EndProperty();
            return;
        }

        float gridWidth = width * (CellSize + CellSpacing) - CellSpacing;
        float startX = position.x + Mathf.Max(0f, (position.width - gridWidth) * 0.5f);

        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                int i = col + row * width;
                if (i >= flatMapProp.arraySize) continue;

                SerializedProperty cell = flatMapProp.GetArrayElementAtIndex(i);
                Rect cellRect = new Rect(
                    startX + col * (CellSize + CellSpacing),
                    y + row * (CellSize + CellSpacing),
                    CellSize, CellSize);

                EditorGUI.PropertyField(cellRect, cell, GUIContent.none);
            }
        }

        EditorGUI.indentLevel--;
        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        if (!property.isExpanded)
            return RowHeight;

        int height = property.FindPropertyRelative("height").intValue;
        float gridHeight = height > 0 ? height * (CellSize + CellSpacing) - CellSpacing : 0f;
        return RowHeight * 2f + 8f + gridHeight;
    }

    // Resizing reshapes the flattened storage (row/column mapping depends on width),
    // which BoardInfluenceZone.Resize already knows how to do correctly. We call it on
    // the live object via reflection, then refresh the SerializedObject to pick up the
    // new array size — this keeps undo/dirty handling correct without duplicating the
    // resize logic here.
    private static void ResizeMap(SerializedProperty property, int newWidth, int newHeight)
    {
        object target = GetTargetObjectOfProperty(property);
        if (target is not BoardInfluenceZone zone) return;

        Undo.RecordObject(property.serializedObject.targetObject, "Resize Influence Map");
        zone.Resize(newWidth, newHeight);
        EditorUtility.SetDirty(property.serializedObject.targetObject);
        property.serializedObject.Update();
    }

    private static object GetTargetObjectOfProperty(SerializedProperty prop)
    {
        string path = prop.propertyPath.Replace(".Array.data[", "[");
        object obj = prop.serializedObject.targetObject;
        string[] elements = path.Split('.');

        foreach (string element in elements)
        {
            if (element.Contains("["))
            {
                string elementName = element.Substring(0, element.IndexOf("["));
                int index = Convert.ToInt32(element.Substring(element.IndexOf("[")).Replace("[", "").Replace("]", ""));
                obj = GetValue(obj, elementName, index);
            }
            else
            {
                obj = GetValue(obj, element);
            }
        }

        return obj;
    }

    private static object GetValue(object source, string name)
    {
        if (source == null) return null;
        Type type = source.GetType();
        while (type != null)
        {
            FieldInfo field = type.GetField(name, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            if (field != null) return field.GetValue(source);
            type = type.BaseType;
        }
        return null;
    }

    private static object GetValue(object source, string name, int index)
    {
        var enumerable = GetValue(source, name) as IEnumerable;
        if (enumerable == null) return null;

        var enumerator = enumerable.GetEnumerator();
        for (int i = 0; i <= index; i++)
        {
            if (!enumerator.MoveNext()) return null;
        }
        return enumerator.Current;
    }
}