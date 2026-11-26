// ArchNet · Core — Bootstrap recipe (ArchNet Hub > Services)
// Creates Assets/ArchNet/Bootstrap/Resources/ArchNetBootstrap.prefab. Being in Resources, it
// is spawned before the first scene of the game, so no scene needs editing. Other services
// add their component under this prefab.
// This assembly only compiles when the ArchNet Hub (com.archnet.hub 2.0.0+) is installed.
// Docs: https://archnet-plateform.fr/#ArchNetCore

using System;
using ArchNet.Installer.Editor;
using UnityEditor;
using UnityEngine;

namespace ArchNet.Core.Editor
{
    public sealed class BootstrapRecipe : ServiceRecipe
    {
        public const string RecipeId = "bootstrap";
        const string PrefabInFolder = "Resources/" + ArchNetBootstrap.ResourceName + ".prefab";

        /// <summary>Where the prefab lives in the project, for recipes that add a service under it.</summary>
        public static string PrefabPath => $"{RecipeRunner.RootFolder}/Bootstrap/{PrefabInFolder}";

        public override string Id => RecipeId;
        public override string DisplayName => "ArchNet Bootstrap";
        public override string Description => "Starts your game services once, before the first scene, and keeps them alive between scenes.";
        public override string Category => "Core";
        public override string FolderName => "Bootstrap";

        public override void Create(RecipeContext context)
        {
            var root = new GameObject(ArchNetBootstrap.ResourceName, typeof(ArchNetBootstrap));
            context.SavePrefab(PrefabInFolder, root);
        }

        /// <summary>
        /// Puts a service prefab under the bootstrap (as a nested prefab, so editing the service
        /// prefab updates it). Does nothing when it is already there.
        /// </summary>
        public static void AddUnderBootstrap(GameObject servicePrefab)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) == null)
                throw new InvalidOperationException($"{PrefabPath} is missing. Add the ArchNet Bootstrap service again (Hub > Services), then retry.");

            GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                foreach (Transform child in root.transform)
                    if (PrefabUtility.GetCorrespondingObjectFromOriginalSource(child.gameObject) == servicePrefab) return;
                PrefabUtility.InstantiatePrefab(servicePrefab, root.transform);
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                ArchNetLog.Info($"Added {servicePrefab.name} under the ArchNet Bootstrap.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }
}
