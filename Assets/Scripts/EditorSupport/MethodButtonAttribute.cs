using System;

namespace Pampero.Editor
{
    [AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public sealed class MethodButtonAttribute : Attribute
    {
        public readonly string Label;
        public readonly bool ShowInPlayMode;
        public readonly bool ShowInEditMode;

        public MethodButtonAttribute(string label = null, bool showInEditMode = true, bool showInPlayMode = true)
        {
            Label = label;
            ShowInEditMode = showInEditMode;
            ShowInPlayMode = showInPlayMode;
        }
    }
}