using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
using WorldHunt;
[Serializable]
[CreateAssetMenu(fileName = "GameData", menuName = "ScriptableObjects/Create GameData", order = 1)]
public class GameData : ScriptableObject
{
    public static GameData Load => Resources.Load<GameData>(typeof(GameData).Name);
    [field: SerializeField] public DataKeeper DataKeeper { get; set; }
    public void SetDataKeeper(DataKeeper value) => DataKeeper = value;
    //_____________ Manage Game Data _____________
    public LevelSavaData GetLevelSaveData() => DataKeeper.levelSavaData;
    public void ResetLevelSaveData() => DataKeeper.levelSavaData = new LevelSavaData();

}
[System.Serializable]
public class LevelSavaData
{
    public int levleIndex;
    public string[,] lettersGrid;
    public Dictionary<string,string> wordPattern = new Dictionary<string, string>();
    public List<PlacedWord> placedWords = new List<PlacedWord>();
    public List<string> answeredWords = new List<string>();
}
