#if UNITY_EDITOR
using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Pampero.Editor
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(MonoBehaviour), true)] // se aplica a todos los MonoBehaviour
    public class MethodButtonEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            // Dibujá el inspector normal primero
            try
            {
                DrawDefaultInspector();
            }
            catch (NullReferenceException ex)
            {
                Debug.LogWarning($"[MethodButtonEditor] Ignoring Unity NRE while drawing default inspector: {ex.Message}");
            }
            try
            {
                DrawDefaultInspector();
            }
            catch (NullReferenceException ex)
            {
                Debug.LogWarning($"[MethodButtonEditor] Ignoring Unity NRE while drawing default inspector: {ex.Message}");
            }

            // Opcional: separador visual
            var rect = EditorGUILayout.GetControlRect(false, 1);
            EditorGUI.DrawRect(rect, new Color(0, 0, 0, 0.1f));
            EditorGUILayout.Space(2);

            // Para el tipo actual, encontrá todos los métodos con [MethodButton]
            var type = target.GetType();
            var methods = type
                .GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Select(m => new
                {
                    Method = m,
                    Attr = m.GetCustomAttributes(typeof(MethodButtonAttribute), true).FirstOrDefault() as MethodButtonAttribute
                })
                .Where(x => x.Attr != null)
                .ToArray();

            if (methods.Length == 0) return;

            foreach (var entry in methods)
            {
                // Filtrado por modo de ejecución
                if (Application.isPlaying && !entry.Attr.ShowInPlayMode) continue;
                if (!Application.isPlaying && !entry.Attr.ShowInEditMode) continue;

                // Requisitos: sin parámetros
                if (entry.Method.GetParameters().Length > 0)
                {
                    EditorGUILayout.HelpBox($"[{entry.Method.Name}] ignorado: los métodos con [MethodButton] no deben tener parámetros.", MessageType.Info);
                    continue;
                }

                var label = string.IsNullOrEmpty(entry.Attr.Label) ? ObjectNames.NicifyVariableName(entry.Method.Name) : entry.Attr.Label;

                using (new EditorGUI.DisabledScope(false))
                {
                    if (GUILayout.Button(label))
                    {
                        foreach (var obj in targets)
                        {
                            try
                            {
                                // instance => target; static => null
                                var instance = entry.Method.IsStatic ? null : obj;
                                entry.Method.Invoke(instance, null);
                                // Marcar la escena/objeto sucio si el método cambia estado serializado
                                if (!entry.Method.IsStatic)
                                    EditorUtility.SetDirty(obj);
                            }
                            catch (TargetInvocationException tie)
                            {
                                Debug.LogException(tie.InnerException ?? tie, (UnityEngine.Object)obj);
                            }
                            catch (System.Exception ex)
                            {
                                Debug.LogException(ex, (UnityEngine.Object)obj);
                            }
                        }
                    }
                }
            }
        }
    }
}
#endif