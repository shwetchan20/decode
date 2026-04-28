using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

namespace FoodLabel
{
    public class DetailView : MonoBehaviour, IDetailView
    {
        private const float FADE_DURATION = 0.3f;

        [SerializeField] private RectTransform _detailPanel;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Transform _nutrientListContainer;
        [SerializeField] private Transform _additiveListContainer;
        [SerializeField] private GameObject _nutrientEntryPrefab;
        [SerializeField] private GameObject _additiveEntryPrefab;
        [SerializeField] private Button _closeButton;
        [SerializeField] private GameObject _additiveSection;

        public UnityEvent OnCloseRequested = new UnityEvent();

        public bool IsVisible => _detailPanel.gameObject.activeSelf;

        private void Awake()
        {
            _closeButton.onClick.AddListener(() => OnCloseRequested.Invoke());
        }

        public void Populate(NutritionData data)
        {
            // Clear nutrient list
            foreach (Transform child in _nutrientListContainer)
                Destroy(child.gameObject);

            foreach (var nutrient in data.nutrients)
            {
                var entry = Instantiate(_nutrientEntryPrefab, _nutrientListContainer);
                var text = entry.GetComponentInChildren<TMP_Text>();
                text.text = $"{nutrient.type}: {nutrient.value:F1}{nutrient.unit} ({nutrient.dailyValuePercent:F0}% DV)";
            }

            // Clear additive list
            foreach (Transform child in _additiveListContainer)
                Destroy(child.gameObject);

            if (data.additives.Count > 0)
            {
                _additiveSection.SetActive(true);
                foreach (var additive in data.additives)
                {
                    var entry = Instantiate(_additiveEntryPrefab, _additiveListContainer);
                    var text = entry.GetComponentInChildren<TMP_Text>();
                    text.text = $"⚠ {additive.name}: {additive.warningText}";
                }
            }
            else
            {
                _additiveSection.SetActive(false);
            }
        }

        public void Show()
        {
            StopAllCoroutines();
            StartCoroutine(FadeIn());
        }

        public void Hide()
        {
            StopAllCoroutines();
            if (_detailPanel.gameObject.activeSelf)
                StartCoroutine(FadeOut());
            else
                _detailPanel.gameObject.SetActive(false);
        }

        private IEnumerator FadeIn()
        {
            _detailPanel.gameObject.SetActive(true);
            _canvasGroup.alpha = 0f;
            _detailPanel.localScale = new Vector3(0.8f, 0.8f, 1f);

            float t = 0f;
            while (t < FADE_DURATION)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / FADE_DURATION);
                _canvasGroup.alpha = p;
                _detailPanel.localScale = Vector3.Lerp(new Vector3(0.8f, 0.8f, 1f), Vector3.one, p);
                yield return null;
            }

            _canvasGroup.alpha = 1f;
            _detailPanel.localScale = Vector3.one;
        }

        private IEnumerator FadeOut()
        {
            float t = 0f;
            while (t < FADE_DURATION)
            {
                t += Time.deltaTime;
                _canvasGroup.alpha = Mathf.Clamp01(1f - t / FADE_DURATION);
                yield return null;
            }

            _detailPanel.gameObject.SetActive(false);
        }
    }
}
