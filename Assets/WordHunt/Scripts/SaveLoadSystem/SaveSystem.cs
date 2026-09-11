using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SaveSystem : MonoBehaviour
{
    private static SaveSystem instance;

    public static SaveSystem Instance =>
        instance != null ? instance : (instance = new GameObject(typeof(SaveSystem).Name).AddComponent<SaveSystem>());
    public GameData gameData { get; set; }


    [RuntimeInitializeOnLoadMethod]
    public static void CreateInstance() =>
       Instance.Initialize();

    private void Initialize()
    {
        DontDestroyOnLoad(gameObject);
        gameData = GameData.Load;

        Load();
    }

    public void Save()
    {
        BinaryFormatter formatter = new BinaryFormatter();

        string path = Application.persistentDataPath + "/data.fun";
        FileStream stream;
        if (!File.Exists(path))
        {
            stream = new FileStream(path, FileMode.Create);
        }
        else
        {
            stream = new FileStream(path, FileMode.Open);
        }


        formatter.Serialize(stream, gameData.DataKeeper.Clone());


        stream.Close();

    }

    public void Load()
    {

        string path = Application.persistentDataPath + "/data.fun";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            gameData.SetDataKeeper((DataKeeper)formatter.Deserialize(stream));
            stream.Close();

        }

    }
    [MenuItem("Actions/Delete Save")]
    public static void DeleteSave()
    {
        string path = Application.persistentDataPath + "/data.fun";
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("Successfuly Removed!");
        }
    }
    public void ResetData()
    {
        DataKeeper resetData = new();
        gameData.SetDataKeeper(resetData.Clone());
    }
}
