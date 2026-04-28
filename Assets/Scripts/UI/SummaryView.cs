using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using TMPro;

namespace FoodLabel
{
    public class SummaryView : MonoBehaviour, ISummaryView, IPointerDownHandler
    {
        [SerializeField] private NutrientRow _rowPrefab;
        [SerializeField] private Transform _rowContainer;
        [SerializeField] private TMP_Text _tapHintText;
        [SerializeField] private CanvasGroup _canvasGroup;

        public UnityEvent OnSummaryTapped;

        private List<NutrientRow> _pool = new List<NutrientRow>();

        public void Populate(NutritionData data)
        {
            if (data == null)
            {
                foreach (var row in _pool)
                    row.gameObject.SetActive(false);
                return;
            }

            // Grow pool if needed
            while (_pool.Count < data.nutrients.Count)
            {
                var newRow = Instantiate(_rowPrefab, _rowContainer);
                _pool.Add(newRow);
            }

            // Populate active rows
            for (int i = 0; i < data.nutrients.Count; i++)
            {
                var nutrient = data.nutrients[i];
                _pool[i].gameObject.SetActive(true);
                _pool[i].SetData(
                    nutrient.type.ToString(),
                    nutrient.value,
                    nutrient.unit,
                    nutrient.risk
                );
            }

            // Hide surplus rows
            for (int i = data.nutrients.Count; i < _pool.Count; i++)
                _pool[i].gameObject.SetActive(false);

            _tapHintText.text = "Tap for details";
        }

        public void SetInteractable(bool interactable)
        {
            _canvasGroup.interactable = interactable;
            _canvasGroup.blocksRaycasts = interactable;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_canvasGroup.interactable)
                OnSummaryTapped.Invoke();
        }
    }
}
