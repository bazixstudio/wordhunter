using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.SceneManagement;
namespace WorldHunt
{
    public class MenuScript : MonoBehaviour
    {
        public Transform miniMenu;

        private Canvas canvas;
        private void Awake()
        {
            canvas = GetComponent<Canvas>();
        }
        public void OnLevelMode()
        {
            UIController.Instance.uiGame.LoadLevel();
            UIController.Instance.ShowGame();
        }

        public void Home()
        {
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
        }

    }
}