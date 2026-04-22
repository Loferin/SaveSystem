using UnityEngine;

public class PlayerPrefsSaveService : ISaveService
{
    private const string Key = "SAVE_DATA";

    public void Save(GameData data)
    {
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(Key, json);
        PlayerPrefs.Save();
    }

    public GameData Load()
    {
        if (!PlayerPrefs.HasKey(Key))
            return new GameData();

        string json = PlayerPrefs.GetString(Key);
        return JsonUtility.FromJson<GameData>(json);
    }
}
