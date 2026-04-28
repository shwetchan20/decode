using UnityEngine;

namespace FoodLabel
{
    public static class RiskColors
    {
        public static readonly Color Low      = new Color(0.18f, 0.80f, 0.44f, 1f); // #2ECC71
        public static readonly Color Moderate = new Color(0.95f, 0.77f, 0.06f, 1f); // #F2C30F
        public static readonly Color High     = new Color(0.91f, 0.30f, 0.24f, 1f); // #E84C3D

        public static Color ForRisk(RiskLevel risk) => risk switch
        {
            RiskLevel.Low      => Low,
            RiskLevel.Moderate => Moderate,
            RiskLevel.High     => High,
            _                  => Color.white
        };
    }
}
