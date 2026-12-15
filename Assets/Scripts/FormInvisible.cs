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
    private bool isHidden = true;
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
            SetupUniformScalePivot();
            initialButtonZAngle = closeButtonRectTransform.localEulerAngles.z;
            currentButtonZAngle = initialButtonZAngle;
            closeButton.onClick.AddListener(TogglePanel);
        }

        if (panelRectTransform != null)
        {
            shownPosition = panelRectTransform.anchoredPosition;
        }
    }

    private void SetupUniformScalePivot()
    {
        if (closeButtonRectTransform == null || panelRectTransform == null)
        {
            return;
        }

        if (closeButtonRectTransform.parent != panelRectTransform)
        {
            return;
        }

        Vector3 parentScale = panelRectTransform.localScale;
        if (Mathf.Approximately(parentScale.x, parentScale.y))
        {
            return;
        }

        float invX = Mathf.Approximately(parentScale.x, 0f) ? 1f : 1f / parentScale.x;
        float invY = Mathf.Approximately(parentScale.y, 0f) ? 1f : 1f / parentScale.y;
        float invZ = Mathf.Approximately(parentScale.z, 0f) ? 1f : 1f / parentScale.z;

        GameObject pivotObject = new GameObject("CloseButtonPivot", typeof(RectTransform));
        RectTransform pivotRect = pivotObject.GetComponent<RectTransform>();
        pivotRect.SetParent(panelRectTransform, false);
        pivotRect.SetSiblingIndex(closeButtonRectTransform.GetSiblingIndex());

        pivotRect.anchorMin = closeButtonRectTransform.anchorMin;
        pivotRect.anchorMax = closeButtonRectTransform.anchorMax;
        pivotRect.pivot = closeButtonRectTransform.pivot;
        pivotRect.anchoredPosition = closeButtonRectTransform.anchoredPosition;
        pivotRect.sizeDelta = Vector2.zero;
        pivotRect.localRotation = Quaternion.identity;
        pivotRect.localScale = new Vector3(invX, invY, invZ);

        Vector2 originalSizeDelta = closeButtonRectTransform.sizeDelta;
        Vector2 originalPivot = closeButtonRectTransform.pivot;
        Vector3 originalScale = closeButtonRectTransform.localScale;
        Quaternion originalRotation = closeButtonRectTransform.localRotation;

        closeButtonRectTransform.SetParent(pivotRect, false);
        closeButtonRectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        closeButtonRectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        closeButtonRectTransform.pivot = originalPivot;
        closeButtonRectTransform.anchoredPosition = Vector2.zero;
        closeButtonRectTransform.sizeDelta = originalSizeDelta;
        closeButtonRectTransform.localRotation = originalRotation;
        closeButtonRectTransform.localScale = new Vector3(
            originalScale.x * parentScale.x,
            originalScale.y * parentScale.y,
            originalScale.z * parentScale.z
        );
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

