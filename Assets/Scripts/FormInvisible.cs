using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FormInvisible : MonoBehaviour
{
    [SerializeField] private Button closeButton;
    [SerializeField] private float animationDuration = 0.3f;

    private RectTransform panelRectTransform;
    private RectTransform closeButtonRectTransform;
    private Vector2 shownPosition;
    private float initialButtonZAngle;
    private float currentButtonZAngle;
    private bool isHidden;
    private Coroutine animationCoroutine;

    void Awake()
    {
        panelRectTransform = GetComponent<RectTransform>();

        if (closeButton == null)
        {
            Transform buttonTransform = transform.Find("CloseButton");
            if (buttonTransform != null)
            {
                closeButton = buttonTransform.GetComponent<Button>();
            }
        }

        if (closeButton != null)
        {
            closeButtonRectTransform = closeButton.GetComponent<RectTransform>();
            initialButtonZAngle = closeButtonRectTransform.localEulerAngles.z;
            currentButtonZAngle = initialButtonZAngle;
            closeButton.onClick.AddListener(TogglePanel);
        }

        if (panelRectTransform != null)
        {
            shownPosition = panelRectTransform.anchoredPosition;
        }
    }

    void OnDestroy()
    {
        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(TogglePanel);
        }
    }

    public void TogglePanel()
    {
        if (panelRectTransform == null)
        {
            return;
        }

        isHidden = !isHidden;

        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }

        animationCoroutine = StartCoroutine(AnimatePanel(isHidden));
    }

    private Vector2 GetHiddenPosition()
    {
        float panelWidthInParentSpace = panelRectTransform.rect.width * Mathf.Abs(panelRectTransform.localScale.x);
        return shownPosition + new Vector2(panelWidthInParentSpace, 0f);
    }

    private IEnumerator AnimatePanel(bool hide)
    {
        Vector2 startPos = panelRectTransform.anchoredPosition;
        Vector2 targetPos = hide ? GetHiddenPosition() : shownPosition;

        float startAngle = currentButtonZAngle;
        float targetAngle = hide ? initialButtonZAngle + 180f : initialButtonZAngle;

        if (animationDuration <= 0f)
        {
            panelRectTransform.anchoredPosition = targetPos;
            SetButtonZAngle(targetAngle);
            animationCoroutine = null;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / animationDuration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);

            panelRectTransform.anchoredPosition = Vector2.LerpUnclamped(startPos, targetPos, eased);

            if (closeButtonRectTransform != null)
            {
                float angle = Mathf.LerpUnclamped(startAngle, targetAngle, eased);
                SetButtonZAngle(angle);
            }

            yield return null;
        }

        panelRectTransform.anchoredPosition = targetPos;
        SetButtonZAngle(targetAngle);
        animationCoroutine = null;
    }

    private void SetButtonZAngle(float zAngle)
    {
        currentButtonZAngle = zAngle;

        if (closeButtonRectTransform == null)
        {
            return;
        }

        Vector3 euler = closeButtonRectTransform.localEulerAngles;
        euler.z = zAngle;
        closeButtonRectTransform.localEulerAngles = euler;
    }
}

