using UnityEngine;
using Vuforia;

namespace FoodLabel
{
    public class FoodLabelObserverHandler : DefaultObserverEventHandler
    {
        [SerializeField] private OverlayController _overlayController;

        protected override void OnTrackingFound()
        {
            base.OnTrackingFound();
            _overlayController.ShowOverlay();
        }

        protected override void OnTrackingLost()
        {
            base.OnTrackingLost();
            _overlayController.HideOverlay();
        }
    }
}
