using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHoverGlowSweep : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image glowImage;
    [SerializeField] private float sweepDuration = 0.18f;
    [SerializeField] private float fadeOutDuration = 0.12f;

    private Coroutine animRoutine;

    private void Awake()
    {
        if (glowImage != null)
        {
            glowImage.type = Image.Type.Filled;
            glowImage.fillMethod = Image.FillMethod.Horizontal;
            glowImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            glowImage.fillAmount = 0f;
            SetAlpha(0f);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        StartAnim(AnimateHoverIn());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        StartAnim(AnimateHoverOut());
    }

    private void StartAnim(IEnumerator routine)
    {
        if (glowImage == null) return;
        if (animRoutine != null) StopCoroutine(animRoutine);
        animRoutine = StartCoroutine(routine);
    }

    private IEnumerator AnimateHoverIn()
    {
        glowImage.fillAmount = 0f;
        SetAlpha(1f);

        float elapsed = 0f;
        while (elapsed < sweepDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            glowImage.fillAmount = Mathf.Clamp01(elapsed / sweepDuration);
            yield return null;
        }
        glowImage.fillAmount = 1f;
    }

    private IEnumerator AnimateHoverOut()
    {
        float startAlpha = glowImage.color.a;
        float elapsed = 0f;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fadeOutDuration);
            SetAlpha(Mathf.Lerp(startAlpha, 0f, t));
            yield return null;
        }

        SetAlpha(0f);
        glowImage.fillAmount = 0f;
    }

    private void SetAlpha(float alpha)
    {
        Color c = glowImage.color;
        c.a = alpha;
        glowImage.color = c;
    }
}