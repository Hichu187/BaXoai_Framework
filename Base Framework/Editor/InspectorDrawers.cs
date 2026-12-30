#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace BaXoai
{
    [CustomPropertyDrawer(typeof(SubclassSelectorAttribute))]
    public class SubclassSelectorDrawer : PropertyDrawer
    {
        private static readonly Dictionary<Type, Type[]> _typeCache = new Dictionary<Type, Type[]>();
        private static readonly Regex _arrayIndex = new Regex(@"\.Array\.data\[(\d+)\]$");

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.ManagedReference)
            {
                EditorGUI.PropertyField(position, property, label, true);
                return;
            }

            FixSharedReference(property);

            EditorGUI.BeginProperty(position, label, property);

            object value = property.managedReferenceValue;
            string typeName = value == null ? "(None)" : ObjectNames.NicifyVariableName(value.GetType().Name);

            Rect buttonRect = new Rect(
                position.x + EditorGUIUtility.labelWidth + 2f,
                position.y,
                position.width - EditorGUIUtility.labelWidth - 2f,
                EditorGUIUtility.singleLineHeight);

            if (EditorGUI.DropdownButton(buttonRect, new GUIContent(typeName), FocusType.Keyboard))
                ShowMenu(property, value?.GetType());

            if (value != null)
                label = new GUIContent(typeName, label.tooltip);

            EditorGUI.PropertyField(position, property, label, true);

            EditorGUI.EndProperty();
        }

        private void ShowMenu(SerializedProperty property, Type current)
        {
            var serializedObject = property.serializedObject;
            string path = property.propertyPath;
            var menu = new GenericMenu();

            menu.AddItem(new GUIContent("(None)"), current == null, () => Assign(serializedObject, path, null));

            foreach (var type in GetTypes(GetBaseType()))
            {
                var t = type;
                menu.AddItem(new GUIContent(ObjectNames.NicifyVariableName(t.Name)), t == current,
                    () => Assign(serializedObject, path, Activator.CreateInstance(t)));
            }

            menu.ShowAsContext();
        }

        private static void Assign(SerializedObject serializedObject, string path, object value)
        {
            serializedObject.Update();
            var property = serializedObject.FindProperty(path);
            if (property == null)
                return;

            Undo.RecordObjects(serializedObject.targetObjects, "Change Type");
            property.managedReferenceValue = value;
            serializedObject.ApplyModifiedProperties();
        }

        private Type GetBaseType()
        {
            Type fieldType = fieldInfo.FieldType;

            if (fieldType.IsArray)
                return fieldType.GetElementType();

            if (fieldType.IsGenericType && fieldType.GetGenericTypeDefinition() == typeof(List<>))
                return fieldType.GetGenericArguments()[0];

            return fieldType;
        }

        private static Type[] GetTypes(Type baseType)
        {
            if (_typeCache.TryGetValue(baseType, out var types))
                return types;

            types = TypeCache.GetTypesDerivedFrom(baseType)
                .Append(baseType)
                .Where(t => !t.IsAbstract
                            && !t.IsGenericTypeDefinition
                            && t.IsSerializable
                            && !typeof(UnityEngine.Object).IsAssignableFrom(t)
                            && t.GetConstructor(Type.EmptyTypes) != null)
                .Distinct()
                .OrderBy(t => t.Name)
                .ToArray();

            _typeCache[baseType] = types;
            return types;
        }

        /// <summary>
        /// Adding an element to a [SerializeReference] array copies the reference of the last element,
        /// so both entries point to the same object. Give the new element its own copy.
        /// </summary>
        private static void FixSharedReference(SerializedProperty property)
        {
            var match = _arrayIndex.Match(property.propertyPath);
            if (!match.Success)
                return;

            int index = int.Parse(match.Groups[1].Value);
            if (index == 0 || property.managedReferenceValue == null)
                return;

            string prevPath = property.propertyPath.Substring(0, match.Index) + $".Array.data[{index - 1}]";
            var prev = property.serializedObject.FindProperty(prevPath);
            if (prev == null || prev.managedReferenceId != property.managedReferenceId)
                return;

            object value = property.managedReferenceValue;
            property.managedReferenceValue = JsonUtility.FromJson(JsonUtility.ToJson(value), value.GetType());
            property.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    [CustomPropertyDrawer(typeof(MinMaxRangeAttribute))]
    public class MinMaxRangeDrawer : PropertyDrawer
    {
        private const float FieldWidth = 50f;
        private const float Gap = 4f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Vector2)
            {
                EditorGUI.PropertyField(position, property, label);
                return;
            }

            var range = (MinMaxRangeAttribute)attribute;

            EditorGUI.BeginProperty(position, label, property);
            position = EditorGUI.PrefixLabel(position, label);

            int indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            Vector2 value = property.vector2Value;
            float min = value.x;
            float max = value.y;

            Rect minRect = new Rect(position.x, position.y, FieldWidth, position.height);
            Rect sliderRect = new Rect(minRect.xMax + Gap, position.y, position.width - (FieldWidth + Gap) * 2f, position.height);
            Rect maxRect = new Rect(sliderRect.xMax + Gap, position.y, FieldWidth, position.height);

            EditorGUI.BeginChangeCheck();
            min = EditorGUI.FloatField(minRect, min);
            EditorGUI.MinMaxSlider(sliderRect, ref min, ref max, range.min, range.max);
            max = EditorGUI.FloatField(maxRect, max);
            if (EditorGUI.EndChangeCheck())
            {
                min = Mathf.Clamp(min, range.min, range.max);
                max = Mathf.Clamp(max, min, range.max);
                property.vector2Value = new Vector2(min, max);
            }

            EditorGUI.indentLevel = indent;
            EditorGUI.EndProperty();
        }
    }
}
#endif
