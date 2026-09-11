using UnityEngine;
using UnityEngine.EventSystems;
namespace WorldHunt
{
    public class LetterObjectPointer : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
    {

        public delegate void ClickAction();
        public event ClickAction MouseDown;
        public event ClickAction MouseUp;
        public event ClickAction MouseExit;
        public event ClickAction MouseEnter;
        private UIGame uiGame;
        private void Awake()
        {
            uiGame = UIController.Instance.uiGame;
        }
        public void OnPointerDown(PointerEventData eventData)
        {
            uiGame.LetterClick((int)pos().x, (int)pos().y, true);

            MouseDown();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            uiGame.LetterClick((int)pos().x, (int)pos().y, false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {

            uiGame.LetterHover((int)pos().x, (int)pos().y);

            MouseEnter();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            MouseExit();
        }

        Vector2 pos()
        {
            string[] numbers = transform.name.Split('-');
            int x = int.Parse(numbers[0]);
            int y = int.Parse(numbers[1]);

            Vector2 pos = new Vector2(x, y);

            return pos;
        }

    }
}
