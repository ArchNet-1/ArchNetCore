// ArchNet · Core — recipe tools
// Shared steps of the service recipes: find the class generated for the game, wire a private
// serialized field, connect a button to a method (a persistent listener the developer sees
// in the Inspector), save a new scene and list it in the build.
// Docs: https://archnet-plateform.fr/#ArchNetCore

using System;
using System.Linq;
using ArchNet.Installer.Editor;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ArchNet.Core.Editor
{
    public static class RecipeTools
    {
        /// <summary>The generated class {namespace}.{className}, which must derive from TBase.</summary>
        public static Type GeneratedType<TBase>(RecipeContext context, string className, string scriptFile) =>
            TypeCache.GetTypesDerivedFrom<TBase>().FirstOrDefault(t => t.FullName == $"{context.Namespace}.{className}")
            ?? throw new InvalidOperationException($"{context.Namespace}.{className} was not found. Check that {context.PathOf(scriptFile)} compiles and keeps its class name and namespace.");

        /// <summary>Sets a (possibly private) serialized object field.</summary>
        public static void Assign(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field)
                ?? throw new InvalidOperationException($"{target.GetType().Name} has no serialized field {field}.");
            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets a (possibly private) serialized array of object references.</summary>
        public static void AssignArray(Object target, string field, params Object[] values)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field)
                ?? throw new InvalidOperationException($"{target.GetType().Name} has no serialized field {field}.");
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Calls target.method() on click, shown in the button's OnClick list.</summary>
        public static void OnClick(Button button, Object target, string method)
        {
            var action = (UnityAction)Delegate.CreateDelegate(typeof(UnityAction), target, method);
            UnityEventTools.AddPersistentListener(button.onClick, action);
        }

        /// <summary>A new empty scene, built by fill, saved at the path and listed in the build; an existing scene is kept.</summary>
        public static void CreateScene(RecipeContext context, string relativePath, bool firstInBuild, Action<Scene> fill)
        {
            string path = context.PathOf(relativePath);
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null)
            {
                ArchNetLog.Info($"Kept the existing {path}.");
            }
            else
            {
                Scene previous = SceneManager.GetActiveScene();
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                try
                {
                    SceneManager.SetActiveScene(scene); // new objects land in this scene
                    fill(scene);
                    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
                    if (!EditorSceneManager.SaveScene(scene, path)) throw new System.IO.IOException($"Unity could not save the scene {path}.");
                }
                finally
                {
                    if (previous.IsValid()) SceneManager.SetActiveScene(previous);
                    EditorSceneManager.CloseScene(scene, true);
                }
                ArchNetLog.Info($"Created {path}.");
            }
            context.Track(path);
            AddToBuild(path, firstInBuild);
        }

        static void AddToBuild(string path, bool first)
        {
            var scenes = EditorBuildSettings.scenes.Where(s => s.path != path).ToList();
            var entry = new EditorBuildSettingsScene(path, true);
            if (first) scenes.Insert(0, entry);
            else scenes.Add(entry);
            EditorBuildSettings.scenes = scenes.ToArray();
            ArchNetLog.Info($"{path} is in the build scene list{(first ? " (first: the game starts there)" : "")}.");
        }

        /// <summary>A camera so the scene draws a background behind its UI.</summary>
        public static Camera AddCamera(Color background)
        {
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            camera.tag = "MainCamera";
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = background;
            camera.transform.position = new Vector3(0f, 1f, -10f);
            return camera;
        }
    }
}
