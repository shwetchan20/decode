using System.Collections.Generic;
using UnityEngine;

namespace FoodLabel
{
    [CreateAssetMenu(menuName = "FoodLabel/NutritionData")]
    public class NutritionData : ScriptableObject
    {
        /// <summary>
        /// Lookup key — matches either a Vuforia image target name or a barcode string.
        /// </summary>
        public string productId;

        public string displayName;
        public List<NutrientInfo> nutrients = new List<NutrientInfo>();
        public List<Additive> additives = new List<Additive>();
    }
}
