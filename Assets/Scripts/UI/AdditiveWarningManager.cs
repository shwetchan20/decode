using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FoodLabel
{
    public class AdditiveWarningManager : MonoBehaviour, IAdditiveWarningManager
    {
        [SerializeField] private GameObject _warningBadge;
        [SerializeField] private CanvasGroup _badgeCanvasGroup;

        public void CheckAdditives(List<Additive> additives)
        {
            if (additives != null && additives.Count > 0)
            {
                _warningBadge.SetActive(true);
                StopAllCoroutines();
                StartCoroutine(PulseLoop());
            }
            else
            {
                StopAllCoroutines();
                _warningBadge.SetActive(false);
            }
        }

        private IEnumerator PulseLoop()
        {
            while (true)
            {
                // Scale up + alpha up phase (0.4s)
                float t = 0f;
                while (t < 0.4f)
                {
                    t += Time.deltaTime;
                    float progress = Mathf.SmoothStep(0f, 1f, t / 0.4f);
                    _warningBadge.transform.localScale = Vector3.Lerp(Vector3.one, new Vector3(1.2f, 1.2f, 1f), progress);
                    _badgeCanvasGroup.alpha = Mathf.Lerp(0.6f, 1.0f, progress);
                    yield return null;
                }

                // Scale down + alpha down phase (0.4s)
                t = 0f;
                while (t < 0.4f)
                {
                    t += Time.deltaTime;
                    float progress = Mathf.SmoothStep(0f, 1f, t / 0.4f);
                    _warningBadge.transform.localScale = Vector3.Lerp(new Vector3(1.2f, 1.2f, 1f), Vector3.one, progress);
                    _badgeCanvasGroup.alpha = Mathf.Lerp(1.0f, 0.6f, progress);
                    yield return null;
                }
            }
        }

        public void StopAllAnimations()
        {
            StopAllCoroutines();
            _warningBadge.transform.localScale = Vector3.one;
            _badgeCanvasGroup.alpha = 1f;
            _warningBadge.SetActive(false);
        }
    }
}
