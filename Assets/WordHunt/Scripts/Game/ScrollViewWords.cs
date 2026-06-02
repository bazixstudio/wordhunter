using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.PlayerSettings;
namespace WorldHunt
{
    public class ScrollViewWords : MonoBehaviour
    {

        private RectTransform rect;

        public static ScrollViewWords instance;
        public GameObject wordCellPrefab;
        public Transform scrollViewContent;
        GameController wh;

        private void Awake()
        {
            instance = this;

            rect = GetComponent<RectTransform>();
            wh = GameController.instance;

        }

        public void SpawnWordCell(string word, float delay)
        {
            GameObject cell = Instantiate(wordCellPrefab, scrollViewContent);
            cell.GetComponent<WordCell>().realWord = word;


            //word = NormalizeArabic(word);
            string pattern = MakeWordPattern(word);
            cell.GetComponentInChildren<Text>().text = pattern;

            cell.transform.DOScale(0, 0.3f).SetEase(Ease.OutBack).From().SetDelay(delay);
        }

        public void CheckWord(string word)
        {
            for (int i = 0; i < scrollViewContent.childCount; i++)
            {
                Text t = scrollViewContent.GetChild(i).GetComponentInChildren<Text>();

                string w = scrollViewContent.GetChild(i).GetComponentInChildren<WordCell>().realWord;

                if (w.ToLower() == word || w.ToLower() == GameController.Reverse(word))
                {
                    HighlightBehaviour highlight = HighlightBehaviour.instance;
                    int counter = (highlight.colorCounter == 0) ? (highlight.colors.Length - 1) : (highlight.colorCounter - 1);
                    scrollViewContent.GetChild(i).GetComponent<Image>().color = highlight.colors[counter];
                    scrollViewContent.GetChild(i).DOPunchScale(Vector3.one, 0.2f, 10, 1);

                    t.text = w;//Fa.faConvert(w);
                }
            }
        }

        public string MakeWordPattern(string word)
        {
            int length = word.Length;
            System.Random rand = new System.Random();

            // حداقل 2 حرف نمایش داده شود (برای جذابیت بازی)
            int minShow = (length <= 4) ? 1 : 2;
            int maxShow = Math.Max(minShow, length / 2); // حداکثر نصف کلمه، ولی رندوم

            int showCount = rand.Next(minShow, maxShow + 1);

            List<int> available = Enumerable.Range(0, length).ToList();
            List<int> selected = new List<int>();

            while (available.Count > 0 && selected.Count < showCount)
            {
                int index = available[rand.Next(available.Count)];
                selected.Add(index);

                // جلوگیری از انتخاب حروف پشت سر هم
                available.Remove(index);
                available.Remove(index - 1);
                available.Remove(index + 1);
            }

            // ساخت رشته خروجی
            List<string> pattern = new List<string>();

            for (int i = 0; i < length; i++)
            {
                if (selected.Contains(i))
                    pattern.Add(word[i].ToString());
                else
                    pattern.Add("-");
            }

            return string.Join(" ", pattern);
        }



        public static string NormalizeArabic(string input)
        {
            return input
                .Replace("ﻋ", "ع").Replace("ﻌ", "ع").Replace("ﻊ", "ع").Replace("ﻉ", "ع")
                .Replace("ﻟ", "ل").Replace("ﻠ", "ل").Replace("ﻞ", "ل").Replace("ﻝ", "ل")
                .Replace("ﯽ", "ی").Replace("ﯾ", "ی").Replace("ﯿ", "ی").Replace("ﻯ", "ی").Replace("ﻱ", "ی")
                .Replace("ﺣ", "ح").Replace("ﺤ", "ح").Replace("ﺢ", "ح").Replace("ﺡ", "ح")
                .Replace("ﻣ", "م").Replace("ﻤ", "م").Replace("ﻢ", "م").Replace("ﻡ", "م")
                .Replace("ﺳ", "س").Replace("ﺴ", "س").Replace("ﺲ", "س").Replace("ﺱ", "س")
                .Replace("ﻋ", "ع");
        }

        public void ShowAllWords()
        {
            var cells = FindObjectsOfType<WordCell>();

            foreach (var cell in cells)
            {
                string w = cell.realWord;
                cell.GetComponentInChildren<Text>().text = w;
            }
        }

        public void ShowRandomUnfoundWord()
        {
            List<WordCell> allCells = scrollViewContent.GetComponentsInChildren<WordCell>().ToList();
            List<WordCell> candidates = new List<WordCell>();

            foreach (var cell in allCells)
            {
                string w = cell.realWord;

                bool alreadyFound =
                    !GameController.instance.insertedWords.Contains(w) &&
                    !GameController.instance.insertedWords.Contains(GameController.Reverse(w));

                bool alreadyHinted = wh.hintedLetters.Contains(w);

                if (!alreadyFound && !alreadyHinted)
                {
                    candidates.Add(cell);
                }
            }

            // اگر چیزی باقی نمانده
            if (candidates.Count == 0)
                return;

            System.Random r = new System.Random();
            WordCell selected = candidates[r.Next(candidates.Count)];

            // ثبت اینکه این کلمه Hint شده
            wh.hintedLetters.Add(selected.realWord);

            // نمایش کلمه کامل
            selected.GetComponentInChildren<Text>().text = selected.realWord;

            // افکت نمایشی
            selected.transform.DOPunchScale(Vector3.one * 0.25f, 0.25f, 10, 0.5f);
        }



    }
}
