using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DropSoundUIController : MonoBehaviour
{
    [Header("対象のBallDrop（順番がKindBlockのドロップダウンに対応）")]
    [SerializeField] private BallDrop[] dropSounds;

    [Header("UI参照（未設定の場合は子オブジェクトから自動検索）")]
    [SerializeField] private TMP_Dropdown kindDropdown;
    [SerializeField] private Slider sizeSlider;
    [SerializeField] private Slider angleSlider;
    [SerializeField] private Slider amountSlider;

    [Header("粒の大きさ（SizeBlock）")]
    [SerializeField] private float minScale = 0.15f;
    [SerializeField] private float maxScale = 1.5f;

    [Header("角度（AngleBlock・度）")]
    [SerializeField] private float minAngle = -45f;
    [SerializeField] private float maxAngle = 45f;

    [Header("霰の量（AmountBlock・1秒あたりの生成数）")]
    [SerializeField] private float minSpawnRate = 0f;
    [SerializeField] private float maxSpawnRate = 60f;

    private void Awake()
    {
        ResolveReferences();
    }

    private void Start()
    {
        SyncInitialUIState();
        RegisterListeners();
        ApplyAllCurrentUIValues();
    }

    private void OnDestroy()
    {
        UnregisterListeners();
    }

    private void ResolveReferences()
    {
        if (kindDropdown == null)
        {
            kindDropdown = FindComponentInChild<TMP_Dropdown>("KindBlock/Dropdown");
        }

        if (sizeSlider == null)
        {
            sizeSlider = FindComponentInChild<Slider>("SizeBlock/Slider");
        }

        if (angleSlider == null)
        {
            angleSlider = FindComponentInChild<Slider>("AngleBlock/Slider");
        }

        if (amountSlider == null)
        {
            amountSlider = FindComponentInChild<Slider>("AmountBlock/Slider");
        }

        if (dropSounds == null || dropSounds.Length == 0)
        {
            dropSounds = FindObjectsByType<BallDrop>();
        }
    }

    private T FindComponentInChild<T>(string relativePath) where T : Component
    {
        Transform target = transform.Find(relativePath);
        return target != null ? target.GetComponent<T>() : null;
    }

    private void SyncInitialUIState()
    {
        if (dropSounds == null || dropSounds.Length == 0)
        {
            return;
        }

        int activeIndex = 0;
        for (int i = 0; i < dropSounds.Length; i++)
        {
            if (dropSounds[i] != null && dropSounds[i].enabled)
            {
                activeIndex = i;
                break;
            }
        }

        BallDrop activeDrop = dropSounds[activeIndex];
        if (activeDrop == null)
        {
            return;
        }

        if (kindDropdown != null)
        {
            int initialKindIndex = dropSounds.Length == 1 ? activeDrop.CurrentSoundSetIndex : activeIndex;
            int clampedIndex = Mathf.Clamp(initialKindIndex, 0, Mathf.Max(0, kindDropdown.options.Count - 1));
            kindDropdown.SetValueWithoutNotify(clampedIndex);
        }

        if (sizeSlider != null)
        {
            float t = Mathf.InverseLerp(minScale, maxScale, activeDrop.SpawnScale);
            sizeSlider.SetValueWithoutNotify(Mathf.Lerp(sizeSlider.minValue, sizeSlider.maxValue, t));
        }

        if (angleSlider != null)
        {
            float t = Mathf.InverseLerp(minAngle, maxAngle, activeDrop.DropAngle);
            angleSlider.SetValueWithoutNotify(Mathf.Lerp(angleSlider.minValue, angleSlider.maxValue, t));
        }

        if (amountSlider != null)
        {
            float t = Mathf.InverseLerp(minSpawnRate, maxSpawnRate, activeDrop.GetCurrentSpawnRate());
            amountSlider.SetValueWithoutNotify(Mathf.Lerp(amountSlider.minValue, amountSlider.maxValue, t));
        }
    }

    private void RegisterListeners()
    {
        if (kindDropdown != null)
        {
            kindDropdown.onValueChanged.AddListener(OnKindChanged);
        }

        if (sizeSlider != null)
        {
            sizeSlider.onValueChanged.AddListener(OnSizeChanged);
        }

        if (angleSlider != null)
        {
            angleSlider.onValueChanged.AddListener(OnAngleChanged);
        }

        if (amountSlider != null)
        {
            amountSlider.onValueChanged.AddListener(OnAmountChanged);
        }
    }

    private void UnregisterListeners()
    {
        if (kindDropdown != null)
        {
            kindDropdown.onValueChanged.RemoveListener(OnKindChanged);
        }

        if (sizeSlider != null)
        {
            sizeSlider.onValueChanged.RemoveListener(OnSizeChanged);
        }

        if (angleSlider != null)
        {
            angleSlider.onValueChanged.RemoveListener(OnAngleChanged);
        }

        if (amountSlider != null)
        {
            amountSlider.onValueChanged.RemoveListener(OnAmountChanged);
        }
    }

    private void ApplyAllCurrentUIValues()
    {
        if (sizeSlider != null)
        {
            OnSizeChanged(sizeSlider.value);
        }

        if (angleSlider != null)
        {
            OnAngleChanged(angleSlider.value);
        }

        if (amountSlider != null)
        {
            OnAmountChanged(amountSlider.value);
        }

        if (kindDropdown != null)
        {
            OnKindChanged(kindDropdown.value);
        }
    }

    private void OnKindChanged(int index)
    {
        if (dropSounds == null || dropSounds.Length == 0)
        {
            return;
        }

        if (dropSounds.Length == 1)
        {
            if (dropSounds[0] != null)
            {
                dropSounds[0].enabled = true;
                dropSounds[0].SetSoundKind(index);
            }
            return;
        }

        for (int i = 0; i < dropSounds.Length; i++)
        {
            if (dropSounds[i] != null)
            {
                dropSounds[i].enabled = (i == index);
            }
        }
    }

    private void OnSizeChanged(float sliderValue)
    {
        if (sizeSlider == null || dropSounds == null)
        {
            return;
        }

        float t = GetNormalizedSliderValue(sizeSlider, sliderValue);
        float scale = Mathf.Lerp(minScale, maxScale, t);

        foreach (BallDrop drop in dropSounds)
        {
            if (drop != null)
            {
                drop.SetSpawnScale(scale);
            }
        }
    }

    private void OnAngleChanged(float sliderValue)
    {
        if (angleSlider == null || dropSounds == null)
        {
            return;
        }

        float t = GetNormalizedSliderValue(angleSlider, sliderValue);
        float angle = Mathf.Lerp(minAngle, maxAngle, t);

        foreach (BallDrop drop in dropSounds)
        {
            if (drop != null)
            {
                drop.SetDropAngle(angle);
            }
        }
    }

    private void OnAmountChanged(float sliderValue)
    {
        if (amountSlider == null || dropSounds == null)
        {
            return;
        }

        float t = GetNormalizedSliderValue(amountSlider, sliderValue);
        float spawnRate = Mathf.Lerp(minSpawnRate, maxSpawnRate, t);

        foreach (BallDrop drop in dropSounds)
        {
            if (drop != null)
            {
                drop.SetSpawnRate(spawnRate);
            }
        }
    }

    private static float GetNormalizedSliderValue(Slider slider, float value)
    {
        return Mathf.Approximately(slider.minValue, slider.maxValue)
            ? 0f
            : Mathf.InverseLerp(slider.minValue, slider.maxValue, value);
    }
}
