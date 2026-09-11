using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using WorldHunt;

public class GroupWordCell : MonoBehaviour
{
    [SerializeField] private GameObject wordCellPrefab;
    [SerializeField] private GameObject subCategoryHeader;
    [SerializeField] private Transform content;
    [SerializeField] private Text subCategoryText;
    public List<WordCell> Initialize(bool isQuize, List<string> words, string subCategory = null)
    {
        if (!isQuize)
        {
            subCategoryHeader.SetActive(true);
            subCategoryText.text = subCategory;
        }
        else
        {
            subCategoryHeader.SetActive(false);
        }
        List<WordCell> wordCells = new List<WordCell>();

        float delay = 0;

        foreach (string word in words)
        {
            WordCell cell = SpawnWordCell(word, delay);
            wordCells.Add(cell);
            delay += 0.05f;
        }
        return wordCells;
    }
    public WordCell SpawnWordCell(string word, float delay)
    {
        WordCell cell = Instantiate(wordCellPrefab, content).GetComponent<WordCell>();
        cell.realWord = word;
        cell.transform.DOScale(0, 0.3f).SetEase(Ease.OutBack).From().SetDelay(delay);

        if (UIController.Instance.uiGame.gameMode == GameMode.Level)
        {
            Dictionary<string, string> wordPattern = SaveSystem.Instance.gameData.GetLevelSaveData().wordPattern;
            if (wordPattern.ContainsKey(word))
            {
                cell.wordText.text = wordPattern[word];
            }
            else
            {
                string pattern = MakeWordPattern(word);
                cell.wordText.text = pattern;
                wordPattern.Add(word, pattern);
            }
        }

        return cell;
    }
    public string MakeWordPattern(string word)
    {
        List<string> pattern = new List<string>();

        //Show Always First Letter in EsmFamil
        if (UIController.Instance.uiGame.gamePlayMode == GamePlayMode.EsmFamil)
        {
            pattern.Add(word.ToCharArray()[0].ToString());
            for (int i = 1; i < word.ToCharArray().Length; i++)
            {
                pattern.Add("-");
            }
            return string.Join(" ", pattern);
        }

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
       pattern = new List<string>();

        for (int i = 0; i < length; i++)
        {
            if (selected.Contains(i))
                pattern.Add(word[i].ToString());
            else
                pattern.Add("-");
        }
        string result = string.Join(" ", pattern);
        return result;
    }
}
