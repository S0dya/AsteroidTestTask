using System.IO;
using PT.Tools.Debugging;
using UnityEngine;

namespace PT.Tools.Save.Services
{
    public class JsonSaveService : ISaveService
    {
        private const string FileName = "save.json";

        private string SavePath => Path.Combine(Application.persistentDataPath, FileName);

        public void Save(SaveData saveData)
        {
            var json = JsonUtility.ToJson(saveData, true);

            File.WriteAllText(SavePath, json);

            DebugManager.Log(DebugCategory.Save, $"Save written to:\n{SavePath}");
        }

        public SaveData Load()
        {
            if (!File.Exists(SavePath))
            {
                DebugManager.Log(DebugCategory.Save, "Save file not found.");
                return null;
            }

            var json = File.ReadAllText(SavePath);

            return JsonUtility.FromJson<SaveData>(json);
        }
    }
}