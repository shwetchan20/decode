using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace FoodLabel
{
    public class NutrientRow : MonoBehaviour, INutrientRow
    {
        [SerializeField] private TMP_Text _labelText;
        [SerializeField] private TMP_Text _valueText;
        [SerializeField] private Image _background;

        public void SetData(string label, float value, string unit, RiskLevel risk)
        {
            _labelText.text  = label;
            _valueText.text  = value.ToString("F1") + " " + unit;
            _background.color = RiskColors.ForRisk(risk);
        }
    }
}
