using Arf.ReflectionUtils;
using System;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(BaseClassAttribute))]
public class BaseClassAttribureEditor : PropertyDrawer
{
    private const float OptionBarHeight = 20;

    private SerializedProperty _property;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        _property = property;
        if (GUI.Button(new Rect(position.xMin, position.yMax - 20f, position.width, OptionBarHeight), $"Select [{property.displayName}]"))
        {
            OnChangeModuleButtonClick();
        }

        if (property.managedReferenceValue != null)
        {
            EditorGUI.PropertyField(position, property, label, true);
        }
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUI.GetPropertyHeight(property) + OptionBarHeight;
    }

    private void OnChangeModuleButtonClick()
    {
        var menu = new GenericMenu();

        Type type = fieldInfo.FieldType;

        if (type.IsArray)
        {
            type = type.GetElementType();
        }
        else if (Reflection.IsGenericList(type))
        {
            type = type.GenericTypeArguments[0];
        }

        foreach (var moduleType in Reflection.GetAllInheritedClasses(type))
        {
            menu.AddItem(new GUIContent($"Add/{moduleType.Name}"),
                false, OnModuleChangeRequest,
                moduleType);
        }

        menu.AddItem(new GUIContent("Remove"),
            false, OnRemoveModuleRequest,
            null);

        menu.ShowAsContext();
    }

    private void OnModuleChangeRequest(object target)
    {
        var module = Activator.CreateInstance((Type)target);
        _property.managedReferenceValue = module;
        _property.serializedObject.ApplyModifiedProperties();
    }

    private void OnRemoveModuleRequest(object target)
    {
        _property.managedReferenceValue = null;
        _property.serializedObject.ApplyModifiedProperties();
    }
}
