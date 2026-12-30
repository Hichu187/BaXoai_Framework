using System;
using UnityEngine;

namespace BaXoai
{
    /// <summary>
    /// Draws a type picker for a [SerializeReference] field (or each element of a [SerializeReference] array/list).
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public sealed class SubclassSelectorAttribute : PropertyAttribute
    {
    }

    /// <summary>
    /// Draws a Vector2 as a min-max slider (x = min, y = max) clamped to [min, max].
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public sealed class MinMaxRangeAttribute : PropertyAttribute
    {
        public readonly float min;
        public readonly float max;

        public MinMaxRangeAttribute(float min, float max)
        {
            this.min = min;
            this.max = max;
        }
    }
}
