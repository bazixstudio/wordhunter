using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using SimpleJSON;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
namespace WorldHunt
{
    public class DatabaseManager : MonoBehaviour
    {
        public static DatabaseManager Instance;

        [ReadOnly]
        public List<MainData> mainDatabase = new List<MainData>();
        [ReadOnly]
        public List<LevelData> levelDatabase = new List<LevelData>();
        [ReadOnly]
        public Quiz[] questions;

        [HideInInspector]
        public char[] alphabet = new char[]
        {
        'ا','ب','پ','ت','ث','ج','چ','ح','خ','د','ذ','ر','ز','ژ',
        'س','ش','ص','ض','ط','ظ','ع','غ','ف','ق','ک','گ','ل','م',
        'ن','و','ه','ی'
        };

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(this);
            }
            else
                Destroy(gameObject);

            LoadMainDatabase();
            LoadQuize();
            LoadLevelDatabase();
        }
        private void LoadMainDatabase()
        {
            TextAsset levelTextAsset = Resources.Load("Data/word_database_export") as TextAsset;
            mainDatabase = JsonConvert.DeserializeObject<List<MainData>>(levelTextAsset.text);
            foreach (MainData data in mainDatabase)
            {
                foreach (Word word in data.words)
                {
                    word.text = word.text.Trim();
                    word.charCount = word.text.Length;
                    string firstLetter = word.text.ToCharArray()[0].ToString();
                    word.firstLetter = firstLetter == "آ" ? "ا" : firstLetter;
                }
            }
        }
        public void LoadQuize()
        {
            TextAsset levelTextAsset = Resources.Load("Data/quiz_database_export") as TextAsset;
            JSONNode quizJsonNode = JSON.Parse(levelTextAsset.text);
            var quiztionArray = quizJsonNode["questions"].AsArray;
            questions = JsonConvert.DeserializeObject<Quiz[]>(quiztionArray.ToString());
        }
        private void LoadLevelDatabase()
        {
            TextAsset levelTextAsset = Resources.Load("Data/levels_config") as TextAsset;
            levelDatabase = JsonConvert.DeserializeObject<List<LevelData>>(levelTextAsset.text);
        }

        #region DataSelect
        private List<WordGameData> RandomWordSelectorNormal(int minLenght, int maxLenght, int subCatCount, int totalWordCount)
        {
            List<WordGameData> selectedWords = new List<WordGameData>();

            int mainIndex = Random.Range(0, mainDatabase.Count);

            int[] randomWordCounts = CalculateRandomWordCount(subCatCount, totalWordCount);

            for (int i = 0; i < subCatCount; i++)
            {
                
            }

            return selectedWords;
        }
        private int[] CalculateRandomWordCount(int subCatCount, int totalWordCount)
        {
            int[] randomWordCounts = new int[subCatCount];
            int maxWordCount = totalWordCount;
            for (int i = 0; i < subCatCount; i++)
            {
                if (i == subCatCount - 1)
                {
                    randomWordCounts[i] = maxWordCount;
                }
                else
                {
                    randomWordCounts[i] = Random.Range(0, maxWordCount);
                    maxWordCount = totalWordCount - randomWordCounts[i];
                }
                Debug.Log("randomWordCounts = " + randomWordCounts[i]);
            }
            return randomWordCounts;
        }
        #endregion
    }
    #region Models
    //MainDataModels
    [Serializable]
    public class MainData
    {
        public int categoryId;
        public string categoryName;
        public List<Subcategory> subCategories = new List<Subcategory>();
        public List<Word> words = new List<Word>();
    }
    [Serializable]
    public class Subcategory
    {
        public int id;
        public string name;
    }
    [Serializable]
    public class Word
    {
        public int[] subCategoryIds;
        public int charCount;
        public string text;
        public string firstLetter;
    }
    public class WordGameData
    {
        public string category;
        public string subCategory;
        public List<string> word = new List<string>();
    }
    //Level Models
    [Serializable]
    public class LevelData
    {
        public int levelId;
        [JsonConverter(typeof(StringEnumConverter))]
        public GamePlayMode mode;
        public string targetLetter;
        public string targetCategory;
        public string targetSubcategory;
        public List<string> words = new List<string>();
    }
    //Quize Models
    [Serializable]
    public struct Quiz
    {
        public string question;
        public string answer;
    }
    public enum GameMode
    {
        Level,
        Offline,
        Online
    }
    public enum GamePlayMode
    {
        Normal,
        EsmFamil,
        Quiz
    }
    public enum Deficulty
    {
        Easy,
        Meduim,
        Hard
    }
    #endregion
}