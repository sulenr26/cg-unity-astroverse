using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CanvasGroup))]
public class PlanetPanelAnimation : MonoBehaviour
{
    public float animationDuration = 0.3f;
    public float startScale = 0.85f;

    private CanvasGroup canvasGroup;
    private Vector3 originalScale;
    private Coroutine currentAnimation;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        originalScale = transform.localScale;
    }

    void OnEnable()
    {
        canvasGroup.alpha = 0f;
        transform.localScale = originalScale * startScale;

        currentAnimation = StartCoroutine(
            AnimatePanel(true)
        );
    }

    public void HidePanel()
    {
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
        }

        currentAnimation = StartCoroutine(
            AnimatePanel(false)
        );
    }

    IEnumerator AnimatePanel(bool opening)
    {
        float elapsed = 0f;

        float initialAlpha = canvasGroup.alpha;
        float targetAlpha = opening ? 1f : 0f;

        Vector3 initialScale = transform.localScale;

        Vector3 targetScale = opening
            ? originalScale
            : originalScale * startScale;

        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = true;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / animationDuration
            );

            float smooth = Mathf.SmoothStep(0f, 1f, t);

            canvasGroup.alpha = Mathf.Lerp(
                initialAlpha, targetAlpha, smooth
            );

            transform.localScale = Vector3.Lerp(
                initialScale, targetScale, smooth
            );

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        transform.localScale = targetScale;

        currentAnimation = null;

        if (opening)
        {
            canvasGroup.interactable = true;
        }
        else
        {
            canvasGroup.blocksRaycasts = false;
            gameObject.SetActive(false);
        }
    }
}