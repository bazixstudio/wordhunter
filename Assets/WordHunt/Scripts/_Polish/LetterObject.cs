using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
namespace WorldHunt
{
    public class LetterObject : MonoBehaviour
    {
        [SerializeField] private Text text;
        public Image image;
        public string data { get; private set; }
        private LetterObjectPointer letterObjectPointer;
        private UIGame uiGame;
        void Awake()
        {
            uiGame = UIController.Instance.uiGame;
            letterObjectPointer = GetComponent<LetterObjectPointer>();
            //SetEvents
            letterObjectPointer.MouseDown += MouseDown;
            letterObjectPointer.MouseUp += MouseUp;
            letterObjectPointer.MouseEnter += MouseEnter;
            letterObjectPointer.MouseExit += MouseExit;

        }

        private void Start()
        {
            transform.DOScale(0, .5f).SetEase(Ease.OutBack).From();
        }
        public void SetText(string letter)
        {
            text.text = letter;
            data = letter;
        }
        #region MouseEvents
        public void MouseDown()
        {
            AudioManager.instance.PlaySound(AudioManager.instance.highlight, 1 + (uiGame.highlightedObjects.Count * 0.2f));
        }

        public void MouseUp()
        {

        }

        public void MouseEnter()
        {
            if (uiGame.activated && uiGame.highlightedObjects.Contains(this))
            {
                AudioManager.instance.PlaySound(AudioManager.instance.highlight, 1 + (uiGame.highlightedObjects.Count * 0.2f));
            }
            else
            {
                AudioManager.instance.PlaySound(AudioManager.instance.select, 1);
            }


            transform.DOScale(1.1f, 0.2f).SetEase(Ease.OutBack);
        }
        public void MouseExit()
        {
            transform.DOScale(1, 0.2f).SetEase(Ease.OutBack);
        }
        #endregion
    }
}
