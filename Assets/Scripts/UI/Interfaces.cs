using System.Collections.Generic;

namespace FoodLabel
{
    public interface INutrientRow
    {
        void SetData(string label, float value, string unit, RiskLevel risk);
    }

    public interface ISummaryView
    {
        void Populate(NutritionData data);
        void SetInteractable(bool interactable);
    }

    public interface IDetailView
    {
        void Populate(NutritionData data);
        void Show();
        void Hide();
        bool IsVisible { get; }
    }

    public interface IAdditiveWarningManager
    {
        void CheckAdditives(List<Additive> additives);
        void StopAllAnimations();
    }

    public interface IOverlayController
    {
        void ShowOverlay();
        void HideOverlay();
        void OnSummaryTapped();
        void OnCloseRequested();
    }
}
