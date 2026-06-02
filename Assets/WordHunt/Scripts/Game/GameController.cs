using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace WorldHunt
{
    public class GameController : MonoBehaviour
    {
        public static GameController instance;

        public delegate void VisualEvents(RectTransform original, RectTransform final);
        public static event VisualEvents FoundWord;

        public delegate void Events();
        public static event Events Finish;

        [Header("Text Asset")]
        public TextAsset wordsSource;
        [SerializeField] private bool filterBadWords;
        [SerializeField] private TextAsset badWordsSource;
        [Space]

        [Header("Grid Settings")]
        [SerializeField] private Vector2 gridSize;
        private List<PlacedWord> placedWords = new List<PlacedWord>();

        [Space]

        [Header("Cell Settings")]
        [SerializeField] private Vector2 cellSize;
        [SerializeField] private Vector2 cellSpacing;
        [Space]

        [Header("References")]
        [SerializeField] private GameObject letterPrefab;
        [SerializeField] private GridLayoutGroup grid;
        [SerializeField] private Text currentWordUI;
        [SerializeField] private Image panelword;
        [SerializeField] private RectTransform wordPreviewImage;
        [SerializeField] private RectTransform PanelImage;

        [Space]

        //List of Words
        [HideInInspector] public List<string> words = new List<string>();
        [HideInInspector] public List<string> insertedWords = new List<string>();

        //Game Detection
        private string word;
        private Vector2 orig;
        private Vector2 dir;
        [HideInInspector] public bool activated;

        [HideInInspector] public List<Transform> highlightedObjects = new List<Transform>();
        [HideInInspector] public HashSet<string> hintedLetters = new HashSet<string>();

        private char[] alphabet = new char[]
        {
        'ا','ب','پ','ت','ث','ج','چ','ح','خ','د','ذ','ر','ز','ژ',
        'س','ش','ص','ض','ط','ظ','ع','غ','ف','ق','ک','گ','ل','م',
        'ن','و','ه','ی'
        };
        private string[,] lettersGrid;
        private Transform[,] lettersTransforms;
        private void Awake()
        {
            instance = this;
            currentWordUI.text = "";
            panelword.gameObject.SetActive(false);
        }

        public void Setup()
        {
            PrepareWords();

            InitializeGrid();

            InsertWordsOnGrid();

            RandomizeEmptyCells();

            DisplaySelectedWords();

        }

        private void PrepareWords()
        {
            words = wordsSource.text.Split(',').ToList();

            //Filtrar palavrões e etc..
            if (filterBadWords)
            {
                List<string> badWords = badWordsSource.text.Split(',').ToList();
                for (int i = 0; i < badWords.Count(); i++)
                {
                    if (words.Contains(badWords[i]))
                    {
                        words.Remove(badWords[i]);
                        print("palavra ofensiva <b>" + badWords[i] + "</b> <color=red> removida</color>");
                    }
                }
            }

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
            lettersGrid = new string[(int)gridSize.x, (int)gridSize.y];
            lettersTransforms = new Transform[(int)gridSize.x, (int)gridSize.y];

            //Fill Grid Data By x , y Index
            for (int x = 0; x < gridSize.x; x++)
            {
                for (int y = 0; y < gridSize.y; y++)
                {

                    lettersGrid[x, y] = "";

                    GameObject letter = Instantiate(letterPrefab, grid.transform);

                    letter.name = x.ToString() + "-" + y.ToString();

                    lettersTransforms[x, y] = letter.transform;

                }
            }

            ApplyGridSettings();
        }

        private void ApplyGridSettings()
        {
            GridLayoutGroup gridLayout = grid;

            gridLayout.cellSize = cellSize;
            gridLayout.spacing = cellSpacing;

            int cellSizeX = (int)gridLayout.cellSize.x + (int)gridLayout.spacing.x;
            int cellSizeY = (int)gridLayout.cellSize.y + (int)gridLayout.spacing.y;

            grid.GetComponent<RectTransform>().sizeDelta = new Vector2(cellSizeX * gridSize.x, 0);
            PanelImage.sizeDelta = new Vector2(cellSizeX * gridSize.x + 50, cellSizeY * gridSize.y + 50);


        }

        private void InsertWordsOnGrid()
        {
            foreach (string word in words)
            {
                System.Random radnom = new System.Random();

                bool inserted = false;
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
                Transform letterTrasform = lettersTransforms[x, y];
                letterTrasform.GetComponentInChildren<Text>().text = Fa.NormalizeArabic(word[i].ToString());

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
                        lettersGrid[x, y] = alphabet[rn.Next(alphabet.Length)].ToString();
                        lettersTransforms[x, y].GetComponentInChildren<Text>().text = lettersGrid[x, y];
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

            foreach (Transform t in highlightedObjects)
            {
                word += t.GetComponentInChildren<Text>().text;
            }
            if (insertedWords.Contains(word) || insertedWords.Contains(Reverse(word)))
            {
                foreach (Transform h in highlightedObjects)
                {
                    h.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);

                    h.transform.DOPunchScale(-Vector3.one, 0.2f, 10, 1);
                }

                //Visual Event
                RectTransform r1 = highlightedObjects[0].GetComponent<RectTransform>();
                RectTransform r2 = highlightedObjects[highlightedObjects.Count() - 1].GetComponent<RectTransform>();
                FoundWord(r1, r2);

                print("<b>" + word.ToUpper() + "</b> was found!");

                ScrollViewWords.instance.CheckWord(word);

                hintedLetters.Add(word);

                panelword.gameObject.SetActive(false);

                insertedWords.Remove(word);
                insertedWords.Remove(Reverse(word));

                if (insertedWords.Count <= 0)
                {
                    Finish();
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
                    lettersTransforms[x, i].GetComponent<Image>().color = selectColor;
                    highlightedObjects.Add(lettersTransforms[x, i]);
                }
            }
            else if (y == orig.y)
            {
                int min = (int)Math.Min(x, orig.x);
                int max = (int)Math.Max(x, orig.x);

                for (int i = min; i <= max; i++)
                {
                    lettersTransforms[i, y].GetComponent<Image>().color = selectColor;
                    highlightedObjects.Add(lettersTransforms[i, y]);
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
                    lettersTransforms[curX, curY].GetComponent<Image>().color = selectColor;
                    highlightedObjects.Add(lettersTransforms[curX, curY]);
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

            foreach (Transform t in highlightedObjects)
                liveWord += t.GetComponentInChildren<Text>().text;

            if (shouldReverse)
                liveWord = new string(liveWord.Reverse().ToArray());

            UpdateLiveWordPreview(liveWord);

        }

        private void ClearWordSelection()
        {
            foreach (Transform h in highlightedObjects)
            {
                h.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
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
            float delay = 0;

            for (int i = 0; i < insertedWords.Count; i++)
            {
                ScrollViewWords.instance.SpawnWordCell(insertedWords[i], delay);
                delay += .05f;
            }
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
                    !insertedWords.Contains(w) &&
                    !insertedWords.Contains(Reverse(w));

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

            Transform cell = lettersTransforms[pos.x, pos.y];

            Image img = cell.GetComponent<Image>();

            Color hintColor = new Color(1f, 0.8f, 0.2f);

            img.color = hintColor;

            cell.DOPunchScale(Vector3.one * 0.3f, 0.4f, 10, 1);

        }

        public void ShowRowHint()
        {
            PlacedWord pw = GetRandomUnfoundWord();
            if (pw == null) return;

            int rows = lettersTransforms.GetLength(0);
            int cols = lettersTransforms.GetLength(1);

            Vector2Int p0 = pw.positions[0];
            Vector2Int p1 = pw.positions[1];

            int dx = p1.x - p0.x;
            int dy = p1.y - p0.y;

            // افقی
            if (dx == 0)
            {
                int row = p0.x;
                for (int y = 0; y < cols; y++)
                    HighlightAndShake(lettersTransforms[row, y]);
            }

            // عمودی
            else if (dy == 0)
            {
                int col = p0.y;
                for (int x = 0; x < rows; x++)
                    HighlightAndShake(lettersTransforms[x, col]);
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
                    HighlightAndShake(lettersTransforms[x, y]);

                    x += dirX;
                    y += dirY;
                }
            }

            // جلوگیری از تکرار
            hintedLetters.Add(pw.word);
        }
        void HighlightAndShake(Transform cell)
        {
            RectTransform rt = cell.GetComponent<RectTransform>();

            // لرزش
            rt.DOShakeAnchorPos(1.8f, 8f, 20, 90f, false, true);

            // پیدا کردن Image هایلایت
            Image highlight = cell.gameObject.GetComponent<Image>();

            // انیمیشن رنگ: Fade In → wait → Fade Out
            highlight.DOFade(0.45f, 0.25f)     // روشن شدن
                     .OnComplete(() =>
                     {
                         highlight.DOFade(0f, 0.7f); // محو شدن
                     });
        }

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
                    insertedWords.Contains(clean) ||
                    insertedWords.Contains(Reverse(clean));

                bool hinted =
                    hintedLetters.Contains(clean);

                if (!found && !hinted)
                    list.Add(pw);
            }

            if (list.Count == 0)
                return null;

            System.Random rn = new System.Random();
            return list[rn.Next(list.Count)];
        }


        [System.Serializable]
        public class PlacedWord
        {
            public string word;
            public List<Vector2Int> positions = new List<Vector2Int>();
        }

    }
}