using System.IO;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int highScore;
}

public static class SaveSystem
{
    private static string FilePath =>
        Path.Combine(Application.persistentDataPath, "save.sav");

    public static void Save(SaveData data)
    {
        File.WriteAllText(FilePath, JsonUtility.ToJson(data));
    }

    public static SaveData Load()
    {
        if (!File.Exists(FilePath)) return new SaveData();   // first launch: no file yet
        return JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
    }
}