using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;

namespace WorldHunt
{
    public class UIGame : MonoBehaviour
    {
        [Header("Grid Settings")]
        [SerializeField] private Vector2 gridSize;
        [SerializeField] private Vector2 boardSize;
        [SerializeField] private Vector2 cellSpacing;

        [Space]
        [Header("PopUp")]
        [SerializeField] private GameObject popUpLevelComplete;
        [Space]
        [Header("References")]
        [SerializeField] private WordCellController wordCellController;
        [SerializeField] private GridLayoutGroup grid;
        [SerializeField] private Image panelword;
        [SerializeField] private RectTransform wordPreviewImage;
        [SerializeField] private RectTransform panelImage;
        [SerializeField] private GameObject letterPrefab;
        [SerializeField] private GameObject normalPanel;
        [SerializeField] private GameObject quizPanel;
        [SerializeField] private Text currentWordUI;
        [SerializeField] private Text categoryText;
        [SerializeField] private Text question;


        public delegate void VisualEvents(RectTransform original, RectTransform final);
        public static event VisualEvents FoundWord;

        public delegate void Events();
        public static event Events Finish;

        //List of Words
        [HideInInspector] public List<string> words = new List<string>();
        [HideInInspector] public List<string> foundedWords;
        private List<string> insertedWords = new List<string>();
        //Game Detection
        [HideInInspector] public bool activated;

        [HideInInspector] public List<LetterObject> highlightedObjects = new List<LetterObject>();
        [HideInInspector] public HashSet<string> hintedLetters = new HashSet<string>();
        [HideInInspector] public GameMode gameMode;
        [HideInInspector] public GamePlayMode gamePlayMode;
        private string word;
        private string subCategory;
        private Vector2 orig;
        private Vector2 dir;

        private string[,] lettersGrid;
        private LetterObject[,] lettersObjects;
        private List<PlacedWord> placedWords = new List<PlacedWord>();
        private void Awake()
        {
            currentWordUI.text = "";
            panelword.gameObject.SetActive(false);
        }
        public void SetupNormal(WordGameData wordGameData, GamePlayMode gamePlayMode)
        {
            categoryText.text = wordGameData.category;
            subCategory = wordGameData.subCategory;
            words = wordGameData.word;
            this.gamePlayMode = gamePlayMode;
            normalPanel.gameObject.SetActive(true);
            quizPanel.gameObject.SetActive(false);

            Initialize();
        }
        public void Initialize()
        {
            PrepareWords();

            if (LoadLevelData())
            {
                InitializeGridSave();

                List<string> words = new List<string>();

                DisplaySelectedWords();

                CheckAnsweredWord();
            }
            else
            {
                InitializeGrid();

                InsertWordsOnGrid();

                RandomizeEmptyCells();

                DisplaySelectedWords();

                SaveLevelData();
            }
        }
        #region Level
        public void LoadLevel()
        {
            ResetLocalData();

            gameMode = GameMode.Level;

            string targetSubcategory;
            LevelData levelData = DatabaseManager.Instance.levelDatabase[SaveSystem.Instance.gameData.GetLevelSaveData().levleIndex];

            if (levelData.mode == GamePlayMode.Normal)
                targetSubcategory = levelData.targetSubcategory;
            else
                targetSubcategory = levelData.targetLetter;

            WordGameData wordGameData = new WordGameData();
            wordGameData.category = $"مرحله | {SaveSystem.Instance.gameData.GetLevelSaveData().levleIndex + 1}  {levelData.targetCategory}";
            wordGameData.subCategory = targetSubcategory;
            wordGameData.word = levelData.words;

            SetupNormal(wordGameData, levelData.mode);
        }
        private void SetNextLevelData()
        {
            int levelIndex = SaveSystem.Instance.gameData.GetLevelSaveData().levleIndex + 1;
            SaveSystem.Instance.gameData.ResetLevelSaveData();
            SaveSystem.Instance.gameData.GetLevelSaveData().levleIndex = levelIndex;
        }
        private void SaveLevelData()
        {
            if (gameMode != GameMode.Level)
                return;

            if (lettersGrid != null && lettersGrid.Length > 0)
                SaveSystem.Instance.gameData.GetLevelSaveData().lettersGrid = lettersGrid;
            if (placedWords.Count > 0)
            {
                SaveSystem.Instance.gameData.GetLevelSaveData().placedWords = placedWords;
            }
            SaveSystem.Instance.Save();
        }
        private bool LoadLevelData()
        {
            if (gameMode != GameMode.Level)
                return false;

            LevelSavaData levelSavaData = SaveSystem.Instance.gameData.GetLevelSaveData();

            if (levelSavaData.lettersGrid != null && levelSavaData.lettersGrid.Length > 0 &&
                 levelSavaData.placedWords.Count > 0)
            {
                lettersGrid = levelSavaData.lettersGrid;
                placedWords = levelSavaData.placedWords;
                foreach (PlacedWord placedWord in levelSavaData.placedWords)
                {
                    insertedWords.Add(placedWord.word);
                }
                //foundedWords = levelSavaData.answeredWords;
                return true;
            }
            else
            {
                return false;
            }
        }
        private void InitializeGridSave()
        {
            lettersObjects = new LetterObject[(int)gridSize.x, (int)gridSize.y];
            for (int x = 0; x < gridSize.x; x++)
            {
                for (int y = 0; y < gridSize.y; y++)
                {

                    GameObject letter = Instantiate(letterPrefab, grid.transform);

                    letter.name = x.ToString() + "-" + y.ToString();

                    lettersObjects[x, y] = letter.GetComponent<LetterObject>();
                    lettersObjects[x, y].SetText(lettersGrid[x, y]);
                }
            }
            ApplyGridSettings();
        }
        private void CheckAnsweredWord()
        {
            List<PlacedWord> candidates = new List<PlacedWord>();
            List<string> answeredWord = SaveSystem.Instance.gameData.GetLevelSaveData().answeredWords;
            ClearWordSelection();
            foreach (PlacedWord placedWord in placedWords)
            {
                string word = placedWord.word;
                if (answeredWord.Contains(word))
                {
                    Canvas.ForceUpdateCanvases();
                    Vector2Int posStart = placedWord.positions[0];
                    Vector2Int posEnd = placedWord.positions[placedWord.positions.Count - 1];
                    Debug.Log(posStart.x + posStart.y + " " + posEnd.x + posEnd.y);
                    RectTransform r1 = lettersObjects[posStart.x, posStart.y].gameObject.GetComponent<RectTransform>();
                    RectTransform r2 = lettersObjects[posEnd.x, posEnd.y].gameObject.GetComponent<RectTransform>();
                    FoundWord(r1, r2);

                    wordCellController.CheckWord(word);

                    hintedLetters.Add(word);

                    panelword.gameObject.SetActive(false);

                    insertedWords.Remove(word);
                    insertedWords.Remove(Reverse(word));
                    foundedWords.Add(word);
                }
            }
        }
        #endregion
        private void ResetLocalData()
        {
            placedWords.Clear();
            insertedWords.Clear();
            foundedWords.Clear();

            wordCellController.ClearWordCell();
            foreach (Transform letter in grid.transform)
                Destroy(letter.gameObject);
        }
        private void PrepareWords()
        {
            //Randomize Words
            for (int i = 0; i < words.Count; i++)
            {
                string temp = words[i];

                System.Random rn = new System.Random();

                int randomIndex = rn.Next(words.Count());
                words[i] = words[randomIndex];
                words[randomIndex] = temp;
            }

            //Filter By Grid Size
            int maxGridDimension = Mathf.Max((int)gridSize.x, (int)gridSize.y);
            words = words.Where(x => x.Length <= maxGridDimension).ToList();
        }

        private void InitializeGrid()
        {
            //if (lettersGrid != null && lettersGrid.Length > 0)
            //    return;

            lettersGrid = new string[(int)gridSize.x, (int)gridSize.y];
            lettersObjects = new LetterObject[(int)gridSize.x, (int)gridSize.y];

            //Fill Grid Data By x , y Index
            for (int x = 0; x < gridSize.x; x++)
            {
                for (int y = 0; y < gridSize.y; y++)
                {

                    lettersGrid[x, y] = "";

                    GameObject letter = Instantiate(letterPrefab, grid.transform);

                    letter.name = x.ToString() + "-" + y.ToString();

                    lettersObjects[x, y] = letter.GetComponent<LetterObject>();

                }
            }

            ApplyGridSettings();
        }

        private void ApplyGridSettings()
        {
            GridLayoutGroup gridLayout = grid;
            Vector2 cellSize = (boardSize / gridSize) - cellSpacing;
            gridLayout.cellSize = cellSize;
            gridLayout.spacing = cellSpacing;

            int cellSizeX = (int)gridLayout.cellSize.x + (int)gridLayout.spacing.x;
            int cellSizeY = (int)gridLayout.cellSize.y + (int)gridLayout.spacing.y;

            grid.GetComponent<RectTransform>().sizeDelta = new Vector2(cellSizeX * gridSize.x, 0);
            panelImage.sizeDelta = new Vector2(cellSizeX * gridSize.x + 50, cellSizeY * gridSize.y + 50);


        }

        private void InsertWordsOnGrid()
        {
            bool inserted = false;
            foreach (string word in words)
            {
                System.Random radnom = new System.Random();


                int tryAmount = 0;

                do
                {
                    int row = radnom.Next((int)gridSize.x);
                    int column = radnom.Next((int)gridSize.y);

                    int dirX = 0; int dirY = 0;

                    while (dirX == 0 && dirY == 0)
                    {
                        dirX = radnom.Next(2);
                        dirY = radnom.Next(2);
                    }

                    inserted = InsertWord(word, row, column, dirX, dirY);

                    tryAmount++;

                } while (!inserted && tryAmount < 100);

                if (inserted)
                    insertedWords.Add(Fa.NormalizeArabic(word));
            }

        }

        private bool InsertWord(string word, int row, int column, int dirX, int dirY)
        {
            if (!CanInsertWordOnGrid(word, row, column, dirX, dirY))
                return false;

            PlacedWord pw = new PlacedWord();
            pw.word = word;

            for (int i = 0; i < word.Length; i++)
            {
                int x = (i * dirX) + row;
                int y = (i * dirY) + column;
                // ذخیره حرف روی Grid
                lettersGrid[x, y] = word[i].ToString();

                // نمایش حرف روی سلول
                lettersObjects[x, y].SetText(Fa.NormalizeArabic(word[i].ToString()));

                // 🔥 اضافه کردن موقعیت حرف به مسیر
                pw.positions.Add(new Vector2Int(x, y));
            }

            // 🔥 ثبت مسیر کلمه در لیست اصلی
            placedWords.Add(pw);

            return true;
        }


        private bool CanInsertWordOnGrid(string word, int row, int column, int dirX, int dirY)
        {
            if (dirX > 0)
            {
                if (row + word.Length > gridSize.x)
                {
                    return false;
                }
            }
            if (dirX < 0)
            {
                if (row - word.Length < 0)
                {
                    return false;
                }
            }
            if (dirY > 0)
            {
                if (column + word.Length > gridSize.y)
                {
                    return false;
                }
            }
            if (dirY < 0)
            {
                if (column - word.Length < 0)
                {
                    return false;
                }
            }

            for (int i = 0; i < word.Length; i++)
            {
                string currentCharOnGrid = (lettersGrid[(i * dirX) + row, (i * dirY) + column]);
                string currentCharOnWord = (word[i].ToString());

                if (currentCharOnGrid != String.Empty && currentCharOnWord != currentCharOnGrid)
                {
                    return false;
                }
            }

            return true;
        }

        private void RandomizeEmptyCells()
        {

            System.Random rn = new System.Random();

            for (int x = 0; x < gridSize.x; x++)
            {
                for (int y = 0; y < gridSize.y; y++)
                {
                    if (lettersGrid[x, y] == string.Empty)
                    {
                        lettersGrid[x, y] = DatabaseManager.Instance.alphabet[rn.Next(DatabaseManager.Instance.alphabet.Length)].ToString();
                        lettersObjects[x, y].SetText(lettersGrid[x, y]);
                    }
                }
            }
        }

        public void LetterClick(int x, int y, bool state)
        {
            activated = state;
            orig = state ? new Vector2(x, y) : orig;
            dir = state ? dir : new Vector2(-1, -1);

            if (!state)
            {
                ValidateWord();
            }

        }

        private void ValidateWord()
        {
            word = string.Empty;

            foreach (LetterObject highlightObject in highlightedObjects)
            {
                word += highlightObject.data;
            }
            if (insertedWords.Contains(word) || insertedWords.Contains(Reverse(word)))
            {
                foreach (LetterObject highlightObject in highlightedObjects)
                {
                    highlightObject.image.color = new Color(1f, 1f, 1f, 0f);

                    highlightObject.transform.DOPunchScale(-Vector3.one, 0.2f, 10, 1);
                }

                //Visual Event
                RectTransform r1 = highlightedObjects[0].GetComponent<RectTransform>();
                RectTransform r2 = highlightedObjects[highlightedObjects.Count() - 1].GetComponent<RectTransform>();
                FoundWord(r1, r2);

                print("<b>" + word.ToUpper() + "</b> was found!");

                wordCellController.CheckWord(word);

                hintedLetters.Add(word);

                panelword.gameObject.SetActive(false);

                insertedWords.Remove(word);
                insertedWords.Remove(Reverse(word));

                if (!foundedWords.Contains(word))
                    foundedWords.Add(word);

                if (insertedWords.Count <= 0)
                {
                    if (gameMode == GameMode.Level)
                        SetNextLevelData();

                    popUpLevelComplete.SetActive(true);
                    Finish();
                }
                else
                {
                    if (gameMode == GameMode.Level)
                    {
                        if (!SaveSystem.Instance.gameData.GetLevelSaveData().answeredWords.Contains(word))
                        {
                            SaveSystem.Instance.gameData.GetLevelSaveData().answeredWords.Add(word);
                            SaveSystem.Instance.Save();
                        }
                    }
                }
            }
            else
            {
                ClearWordSelection();
            }
        }
        public void LetterHover(int x, int y)
        {
            if (activated)
            {
                dir = new Vector2(x, y);
                if (IsLetterAligned(x, y))
                {
                    HighlightSelectedLetters(x, y);
                }
            }
        }

        private void HighlightSelectedLetters(int x, int y)
        {

            ClearWordSelection();

            Color selectColor = HighlightBehaviour.instance.colors[HighlightBehaviour.instance.colorCounter];

            if (x == orig.x)
            {
                int min = (int)Math.Min(y, orig.y);
                int max = (int)Math.Max(y, orig.y);

                for (int i = min; i <= max; i++)
                {
                    lettersObjects[x, i].image.color = selectColor;
                    highlightedObjects.Add(lettersObjects[x, i]);
                }
            }
            else if (y == orig.y)
            {
                int min = (int)Math.Min(x, orig.x);
                int max = (int)Math.Max(x, orig.x);

                for (int i = min; i <= max; i++)
                {
                    lettersObjects[i, y].image.color = selectColor;
                    highlightedObjects.Add(lettersObjects[i, y]);
                }
            }
            else
            {

                // Increment according to direction (left and up decrement)
                int incX = (orig.x > x) ? -1 : 1;
                int incY = (orig.y > y) ? -1 : 1;
                int steps = (int)Math.Abs(orig.x - x);

                // Paints from (orig.x, orig.y) to (x, y)
                for (int i = 0, curX = (int)orig.x, curY = (int)orig.y; i <= steps; i++, curX += incX, curY += incY)
                {
                    lettersObjects[curX, curY].image.color = selectColor;
                    highlightedObjects.Add(lettersObjects[curX, curY]);
                }
            }
            panelword.color = selectColor;
            bool shouldReverse = false;

            // افقی
            if (orig.y == y)
            {
                shouldReverse = orig.x > x;
            }
            // عمودی
            else if (orig.x == x)
            {
                shouldReverse = orig.y > y;
            }
            // اریب
            else
            {
                shouldReverse = false;
            }
            string liveWord = "";

            foreach (LetterObject highlightObject in highlightedObjects)
                liveWord += highlightObject.data;

            if (shouldReverse)
                liveWord = new string(liveWord.Reverse().ToArray());

            UpdateLiveWordPreview(liveWord);

        }

        private void ClearWordSelection()
        {
            foreach (LetterObject highlightObject in highlightedObjects)
            {
                highlightObject.image.color = new Color(1f, 1f, 1f, 0f);
            }

            highlightedObjects.Clear();

            currentWordUI.text = "";
            panelword.gameObject.SetActive(false);
        }

        public bool IsLetterAligned(int x, int y)
        {
            return (orig.x == x || orig.y == y || Math.Abs(orig.x - x) == Math.Abs(orig.y - y));
        }

        private void DisplaySelectedWords()
        {
            wordCellController.SpawnWordCell(false, insertedWords, subCategory);
        }

        public static string Reverse(string s)
        {
            char[] charArray = s.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }


        private void UpdateLiveWordPreview(string liveWord)
        {
            if (highlightedObjects.Count == 0)
            {
                currentWordUI.text = "";
                panelword.gameObject.SetActive(false);
                return;
            }
            panelword.gameObject.SetActive(true);
            currentWordUI.text = Fa.NormalizeArabic(liveWord);

            float w = currentWordUI.preferredWidth;

            float padding = 40f;

            // تنظیم عرض Image
            wordPreviewImage.sizeDelta = new Vector2(w + padding, wordPreviewImage.sizeDelta.y);
        }

        public void ShowFirstLetterHint()
        {
            List<PlacedWord> candidates = new List<PlacedWord>();

            foreach (PlacedWord pw in placedWords)
            {
                string w = pw.word;

                Debug.Log(w);

                bool alreadyFound =
                    !foundedWords.Contains(w) &&
                    !foundedWords.Contains(Reverse(w));

                bool alreadyHinted = hintedLetters.Contains(w);

                if (alreadyFound && !alreadyHinted)
                    candidates.Add(pw);
            }

            if (candidates.Count == 0)
            {
                Debug.Log("No words left for hint");
                return;
            }

            System.Random rn = new System.Random();
            PlacedWord selected = candidates[rn.Next(candidates.Count)];

            string w2 = selected.word;

            hintedLetters.Add(w2);

            Vector2Int pos = selected.positions[0];

            LetterObject cell = lettersObjects[pos.x, pos.y];

            Color hintColor = new Color(1f, 0.8f, 0.2f);

            cell.image.color = hintColor;

            cell.transform.DOPunchScale(Vector3.one * 0.3f, 0.4f, 10, 1);

        }

        public void ShowRowHint()
        {
            PlacedWord pw = GetRandomUnfoundWord();
            Debug.Log(pw);
            if (pw == null) return;

            int rows = lettersObjects.GetLength(0);
            int cols = lettersObjects.GetLength(1);

            Vector2Int p0 = pw.positions[0];
            Vector2Int p1 = pw.positions[1];

            int dx = p1.x - p0.x;
            int dy = p1.y - p0.y;

            // افقی
            if (dx == 0)
            {
                int row = p0.x;
                for (int y = 0; y < cols; y++)
                    HighlightAndShake(lettersObjects[row, y]);
            }

            // عمودی
            else if (dy == 0)
            {
                int col = p0.y;
                for (int x = 0; x < rows; x++)
                    HighlightAndShake(lettersObjects[x, col]);
            }

            // اریب ↘ یا ↙
            else
            {
                int dirX = dx > 0 ? 1 : -1;
                int dirY = dy > 0 ? 1 : -1;

                int startX = p0.x;
                int startY = p0.y;

                // پیدا کردن اولین خانهٔ قابل دسترسی روی اریب
                while (IsInside(startX - dirX, startY - dirY, rows, cols))
                {
                    startX -= dirX;
                    startY -= dirY;
                }

                int x = startX;
                int y = startY;

                while (IsInside(x, y, rows, cols))
                {
                    HighlightAndShake(lettersObjects[x, y]);

                    x += dirX;
                    y += dirY;
                }
            }

            // جلوگیری از تکرار
            hintedLetters.Add(pw.word);
        }
        void HighlightAndShake(LetterObject cell)
        {
            RectTransform rt = cell.GetComponent<RectTransform>();

            // لرزش
            rt.DOShakeAnchorPos(1.8f, 8f, 20, 90f, false, true);

            // پیدا کردن Image هایلایت
            Image highlight = cell.image;

            // انیمیشن رنگ: Fade In → wait → Fade Out
            highlight.DOFade(0.45f, 0.25f)     // روشن شدن
                     .OnComplete(() =>
                     {
                         highlight.DOFade(0f, 0.7f); // محو شدن
                     });
        }
        #region Buttons
        public void OnNextLevel()
        {
            popUpLevelComplete.gameObject.SetActive(false);
            LoadLevel();
        }
        #endregion
        bool IsInside(int x, int y, int rows, int cols)
        {
            return x >= 0 && x < rows && y >= 0 && y < cols;
        }

        private PlacedWord GetRandomUnfoundWord()
        {
            List<PlacedWord> list = new List<PlacedWord>();

            foreach (PlacedWord pw in placedWords)
            {
                string clean = pw.word;

                bool found =
                foundedWords.Contains(clean) ||
                foundedWords.Contains(Reverse(clean));

                bool hinted =
                    hintedLetters.Contains(clean);

                if (!found && !hinted)
                    list.Add(pw);
                Debug.Log(found.ToString() + hinted);
            }

            if (list.Count == 0)
                return null;

            System.Random rn = new System.Random();
            return list[rn.Next(list.Count)];
        }

    }
    [System.Serializable]
    public class PlacedWord
    {
        public string word;
        public List<Vector2Int> positions = new List<Vector2Int>();
    }
    [System.Serializable]
    public struct Vector2Int
    {
        public int x;
        public int y;
        public Vector2Int(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }
}