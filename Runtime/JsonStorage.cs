// ArchNet · Core — JSON storage
// Reads and writes a [Serializable] class as a JSON file under Application.persistentDataPath.
// Writing goes through a temporary file and keeps the previous version as .bak, so a crash
// mid-save never leaves a broken file: loading falls back to the .bak.
// Docs: https://archnet-plateform.fr/#ArchNetCore

using System;
using System.IO;
using UnityEngine;

namespace ArchNet.Core
{
    public static class JsonStorage
    {
        const string BackupSuffix = ".bak";
        const string TempSuffix = ".tmp";

        // Tests point this at a temporary folder.
        internal static string RootOverride;

        public static string Root => Path.GetFullPath(RootOverride ?? Application.persistentDataPath);

        // Windows paths ignore case; Linux, Android, macOS and iOS paths may not.
        static StringComparison PathComparison => Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

        /// <summary>Full path of a file under Root. Refuses paths that leave Root ("../").</summary>
        public static string FullPath(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                throw new ArgumentException("Give a file name, e.g. \"settings.json\".", nameof(relativePath));
            string root = Root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string full = Path.GetFullPath(Path.Combine(root, relativePath));
            if (!full.StartsWith(root, PathComparison))
                throw new ArgumentException($"\"{relativePath}\" must stay inside {root}.", nameof(relativePath));
            return full;
        }

        // shortcut: on WebGL, persistentDataPath is IndexedDB and is flushed by the browser later; add a JS sync if a WebGL game needs instant saves.
        public static void Save<T>(string relativePath, T data, bool prettyPrint = true)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            string path = FullPath(relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + TempSuffix;
            File.WriteAllText(temp, JsonUtility.ToJson(data, prettyPrint));
            if (!File.Exists(path))
            {
                File.Move(temp, path);
                return;
            }
            try
            {
                File.Replace(temp, path, path + BackupSuffix);
            }
            catch (Exception exception) when (exception is PlatformNotSupportedException || exception is IOException)
            {
                // Some file systems cannot replace atomically: copy instead, keeping the backup.
                File.Copy(path, path + BackupSuffix, true);
                File.Copy(temp, path, true);
                File.Delete(temp);
            }
        }

        /// <summary>Loads the file, or its .bak when the file is missing or unreadable.</summary>
        public static bool TryLoad<T>(string relativePath, out T data)
        {
            string path = FullPath(relativePath);
            return TryRead(path, out data) || TryRead(path + BackupSuffix, out data);
        }

        public static T Load<T>(string relativePath, T fallback) => TryLoad(relativePath, out T data) ? data : fallback;

        public static bool Exists(string relativePath) => File.Exists(FullPath(relativePath));

        public static void Delete(string relativePath)
        {
            string path = FullPath(relativePath);
            File.Delete(path);
            File.Delete(path + BackupSuffix);
            File.Delete(path + TempSuffix);
        }

        static bool TryRead<T>(string path, out T data)
        {
            data = default;
            if (!File.Exists(path)) return false;
            try
            {
                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json)) return false;
                data = JsonUtility.FromJson<T>(json);
                return data != null;
            }
            catch (Exception exception) when (exception is ArgumentException || exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogWarning($"[ArchNet] Could not read {path}: {exception.Message}");
                return false;
            }
        }
    }
}
