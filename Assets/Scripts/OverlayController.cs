using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace FoodLabel
{
    public class OverlayController : MonoBehaviour, IOverlayController
    {
        [SerializeField] private string _productId;
        [SerializeField] private SummaryView _summaryView;
        [SerializeField] private DetailView _detailView;
        [SerializeField] private AdditiveWarningManager _warningManager;
        [SerializeField] private GameObject _overlayRoot;
        [SerializeField] private TMP_Text _fallbackText;

        private NutritionData _data;
        private bool _dataLoaded;

        private void Awake()
        {
            _data = Resources.Load<NutritionData>($"NutritionData/{_productId}");
            if (_data == null)
                Debug.LogWarning($"[OverlayController] No NutritionData found for productId: '{_productId}'");

            _summaryView.OnSummaryTapped.AddListener(OnSummaryTapped);
            _detailView.OnCloseRequested.AddListener(OnCloseRequested);
        }

        public void ShowOverlay()
        {
            StopAllCoroutines();
            _overlayRoot.SetActive(true);

            if (_data != null)
            {
                _fallbackText.gameObject.SetActive(false);
                _summaryView.Populate(_data);
                _summaryView.SetInteractable(true);
                _detailView.Hide();
                _warningManager.CheckAdditives(_data.additives);
            }
            else
            {
                _fallbackText.gameObject.SetActive(true);
                _summaryView.SetInteractable(false);
                _warningManager.CheckAdditives(new List<Additive>());
            }
        }

        public void HideOverlay()
        {
            StopAllCoroutines();
            _overlayRoot.SetActive(false);
            _warningManager.StopAllAnimations();
        }

        public void OnSummaryTapped()
        {
            if (_detailView.IsVisible) return;

            _summaryView.SetInteractable(false);
            _detailView.Populate(_data);
            _detailView.Show();
        }

        public void OnCloseRequested()
        {
            _detailView.Hide();
            _summaryView.SetInteractable(true);
        }
    }
}
