using UnityEngine;
using DG.Tweening;
namespace WorldHunt
{
    public class HighlightBehaviour : MonoBehaviour
    {

        public static HighlightBehaviour instance;

        public GameObject lineRendererPrefab;

        public Color[] colors;
        public int colorCounter;

        private void Awake()
        {
            instance = this;
            UIGame.FoundWord += SetLineRenderer;

            UIGame.Finish += ClearLine;
        }

        void SetLineRenderer(RectTransform t1, RectTransform t2)
        {
            Debug.Log("SetLineRenderer");
            GameObject line = Instantiate(lineRendererPrefab, transform);

            var lr = line.GetComponent<LineRenderer>();

            lr.startColor = colors[colorCounter];
            lr.endColor = colors[colorCounter];
            colorCounter = (colorCounter == colors.Length - 1) ? 0 : colorCounter + 1;

            // تنظیمات خط (به دلخواه)
            lr.positionCount = 2;
            lr.startWidth = 4f;
            lr.endWidth = 4f;
            lr.numCapVertices = 15;      // Round Cap
            lr.numCornerVertices = 0;   // Round Corner


            // دریافت Canvas
            Canvas canvas = GetComponentInParent<Canvas>();


            Vector3 p1Screen = RectTransformUtility.WorldToScreenPoint(null, t1.position);
            Vector3 p2Screen = RectTransformUtility.WorldToScreenPoint(null, t2.position);

            RectTransform canvasRect = canvas.GetComponent<RectTransform>();

            Vector3 w1, w2;
            RectTransformUtility.ScreenPointToWorldPointInRectangle(canvasRect, p1Screen, null, out w1);
            RectTransformUtility.ScreenPointToWorldPointInRectangle(canvasRect, p2Screen, null, out w2);

            lr.SetPosition(0, w1);
            lr.SetPosition(1, w2);

            // انیمیشن Scale
            line.transform.localScale = Vector3.zero;
            line.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);

        }
        private void ClearLine()
        {
            foreach(Transform line in transform)
                Destroy(line.gameObject);
        }
        private void OnDestroy()
        {
            UIGame.FoundWord -= SetLineRenderer;
        }
    }
}