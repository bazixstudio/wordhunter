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
    public class WordCellController : MonoBehaviour
    {
        [SerializeField] private GameObject groupWordCellPrefab;
        [SerializeField] private Transform content;

        private UIGame uiGame;
        private List<WordCell> wordCells = new List<WordCell>();
        private void Awake()
        {
            uiGame = UIController.Instance.uiGame;
        }
        public void ClearWordCell()
        {
            foreach(Transform groupWordCell in content.transform)
            {
                Destroy(groupWordCell.gameObject);
            }
            wordCells.Clear();
        }
        public void SpawnWordCell(bool isQuiz, List<string> words, string subCategory = null)
        {
            GroupWordCell groupWordCell = Instantiate(groupWordCellPrefab, content).GetComponent<GroupWordCell>();
            if (!isQuiz)
            {
                wordCells.AddRange(groupWordCell.Initialize(isQuiz, words, subCategory));
            }

            //WordCell cell = Instantiate(wordCellPrefab, content).GetComponent<WordCell>();
            //cell.realWord = word;
            //wordCells.Add(cell);

            ////word = NormalizeArabic(word);
            //string pattern = MakeWordPattern(word);
            //cell.wordText.text = pattern;

            //cell.transform.DOScale(0, 0.3f).SetEase(Ease.OutBack).From().SetDelay(delay);
        }

        public void CheckWord(string word)
        {
            foreach (WordCell cell in wordCells)
            {
                string realWord = cell.realWord;
                Debug.Log(realWord + word);
                if (realWord.ToLower() == word || realWord.ToLower() == UIGame.Reverse(word))
                {
                    HighlightBehaviour highlight = HighlightBehaviour.instance;
                    int counter = (highlight.colorCounter == 0) ? (highlight.colors.Length - 1) : (highlight.colorCounter - 1);
                    cell.image.color = highlight.colors[counter];
                    cell.transform.DOPunchScale(Vector3.one, 0.2f, 10, 1);

                    cell.wordText.text = realWord;//Fa.faConvert(w);
                }
            }
        }
        public void ShowAllWords()
        {
            foreach (var cell in wordCells)
            {
                string realWord = cell.realWord;
                cell.wordText.text = realWord;
            }
        }

        public void ShowRandomUnfoundWord()
        {
            List<WordCell> candidates = new List<WordCell>();

            foreach (var cell in wordCells)
            {
                string realWord = cell.realWord;

                bool alreadyFound =
                    uiGame.foundedWords.Contains(realWord) &&
                    uiGame.foundedWords.Contains(UIGame.Reverse(realWord));

                bool alreadyHinted = uiGame.hintedLetters.Contains(realWord);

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
            uiGame.hintedLetters.Add(selected.realWord);

            // نمایش کلمه کامل
            selected.wordText.text = selected.realWord;

            // افکت نمایشی
            selected.transform.DOPunchScale(Vector3.one * 0.25f, 0.25f, 10, 0.5f);
        }
    }
}
