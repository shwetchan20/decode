using System;

namespace FoodLabel
{
    [Serializable]
    public class NutrientInfo
    {
        public NutrientType type;
        public float value;
        public string unit;
        public float dailyValuePercent;
        public RiskLevel risk;
    }

    [Serializable]
    public class Additive
    {
        public string name;
        public string warningText;
        public RiskLevel risk;
    }
}
