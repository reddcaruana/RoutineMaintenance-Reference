using System;
using System.IO;
using System.Linq;
using Game.Items;
using Game.World;
using UnityEngine;

namespace Game.Saving
{
    // SaveData is a snapshot.
    // It holds values we can write to a file instead of references to objects in the scene.
    [Serializable]
    public class SaveData
    {
        public Vector3 playerPosition;
        public ItemType[] objectives;
        public ItemType[] inventory;
        public string passcode;
        public bool securityDoorUnlocked;
        public bool exitDoorUnlocked;
        public bool motherboardRepaired;
    }

    // These static methods share one save slot. No GameObject is needed to read or write it.
    public static class SaveSystem
    {
        private static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");
        public static bool HasSave => File.Exists(FilePath);

        public static bool Save(SaveData data)
        {
            // A try/catch block will prevent the game from crashing
            try
            {
                // Pretty printing makes the fields easy to inspect during a lesson.
                var json = JsonUtility.ToJson(data, true);
                File.WriteAllText(FilePath, json);
                return true;
            }
            catch (Exception error)
            {
                Debug.LogWarning(error.Message);
                return false;
            }
        }

        public static bool TryLoad(out SaveData data)
        {
            data = null;
            if (!HasSave)
                return false;

            try
            {
                var json = File.ReadAllText(FilePath);
                data = JsonUtility.FromJson<SaveData>(json);
                
                // Check the data before GameSession changes the room.
                // A readable file can still contain invalid values.
                
                return data is { objectives: { Length: > 0 } }
                       && data.objectives.All(item => Enum.IsDefined(typeof(ItemType), item))
                       
                       && data.inventory != null
                       && data.inventory.All(data.objectives.Contains)
                       
                       && data.passcode != null
                       && data.passcode.Length == PasscodeManager.Instance.Length
                       && data.passcode.All(char.IsDigit);
            }
            catch (Exception error)
            {
                Debug.LogWarning(error.Message);
                return false;
            }
        }
    }
}
