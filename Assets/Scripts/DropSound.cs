using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class BallDrop : MonoBehaviour
{
    [Header("音源設定（KindBlockで切替）")]
    [SerializeField] private SoundSet[] soundSets;
    [SerializeField] private int currentSoundSetIndex = 0;

    [Header("音源設定（フォールバック用）")]
    [SerializeField] private AudioClip impactSound1;
    [SerializeField] private AudioClip impactSound2;
    [SerializeField] private AudioClip impactSound3;
    [SerializeField] private AudioClip impactSound4;
    [SerializeField] private AudioClip impactSound5;
    [SerializeField] private AudioClip impactSound6;
    [SerializeField] private AudioClip impactSound7;
    [SerializeField] private AudioClip impactSound8;
    [SerializeField] private AudioClip impactSound9;
    [SerializeField] private float audioPitchRandomize = 0f;

    [Header("見た目設定")]
    [SerializeField] private Material ballMaterial;

    [Header("生成設定")]
    [SerializeField] private float spawnInterval = 1.0f;
    [SerializeField] private float spawnIntervalRandomize = 0.1f;
    [SerializeField] private float spawnHeight = 5.0f;
    [SerializeField] private float spawnScale = 0.5f;
    [SerializeField] private float dropAngle = 0f;
    [SerializeField] private float dropSpeed = 15.0f;
    [SerializeField] private float ballLifetime = 8.0f;
    [SerializeField] private int maxSpawnsPerFrame = 10;

    [Header("消滅設定")]
    [SerializeField] private float destroyBelowY = -30.0f;
    [SerializeField] private float shrinkDelayAfterHit = 0.15f;
    [SerializeField] private float shrinkDuration = 0.35f;

    [Header("生成範囲")]
    [SerializeField] private Vector3 spawnCenter = Vector3.zero;
    [SerializeField] private float rangeX = 5.0f;
    [SerializeField] private float rangeZ = 5.0f;

    private float timer;
    private float nextRandomDelay = 0f;
    private bool isSpawningEnabled = true;
    private Material runtimeFallbackMaterial;
    private bool ownsFallbackMaterial;

    public float SpawnScale => spawnScale;
    public float DropAngle => dropAngle;
    public float SpawnInterval => spawnInterval;
    public Vector3 SpawnCenter => spawnCenter;
    public bool IsSpawningEnabled => isSpawningEnabled;
    public int CurrentSoundSetIndex => currentSoundSetIndex;

    public void SetSpawnCenter(Vector3 center)
    {
        spawnCenter = center;
    }

    public void SetSoundKind(int index)
    {
        if (soundSets == null || soundSets.Length == 0)
        {
            currentSoundSetIndex = 0;
            return;
        }

        currentSoundSetIndex = Mathf.Clamp(index, 0, soundSets.Length - 1);
    }

    public float GetCurrentSpawnRate()
    {
        if (!isSpawningEnabled)
        {
            return 0f;
        }

        float averageInterval = spawnInterval > 0f
            ? spawnInterval + Mathf.Min(spawnIntervalRandomize, spawnInterval * 0.5f) * 0.5f
            : spawnIntervalRandomize;

        return averageInterval > 0.0001f ? 1f / averageInterval : 0f;
    }

    public void SetSpawnScale(float scale)
    {
        spawnScale = Mathf.Max(0.01f, scale);
    }

    public void SetDropAngle(float angleDegrees)
    {
        dropAngle = Mathf.Clamp(angleDegrees, -80f, 80f);
    }

    public void SetSpawnRate(float ballsPerSecond)
    {
        if (ballsPerSecond <= 0.001f)
        {
            isSpawningEnabled = false;
            timer = 0f;
            return;
        }

        isSpawningEnabled = true;
        spawnInterval = 1f / ballsPerSecond;
        float effectiveRandomize = Mathf.Min(spawnIntervalRandomize, spawnInterval * 0.5f);
        nextRandomDelay = Mathf.Min(nextRandomDelay, effectiveRandomize);
    }

    private void Update()
    {
        if (!isSpawningEnabled)
        {
            return;
        }

        timer += Time.deltaTime;

        float effectiveRandomize = spawnInterval > 0f
            ? Mathf.Min(spawnIntervalRandomize, spawnInterval * 0.5f)
            : spawnIntervalRandomize;

        int spawnedThisFrame = 0;
        int limit = Mathf.Max(1, maxSpawnsPerFrame);

        while (spawnedThisFrame < limit)
        {
            float targetInterval = Mathf.Max(0.001f, spawnInterval + nextRandomDelay);
            if (timer < targetInterval)
            {
                break;
            }

            timer -= targetInterval;
            nextRandomDelay = Random.Range(0f, effectiveRandomize);
            SpawnBall();
            spawnedThisFrame++;
        }

        // フレームレート低下時などにタイマーが過剰に蓄積しないよう制限
        float maxTimer = Mathf.Max(0.001f, spawnInterval + effectiveRandomize);
        if (timer > maxTimer)
        {
            timer = maxTimer;
        }
    }

    private void OnDestroy()
    {
        if (ownsFallbackMaterial && runtimeFallbackMaterial != null)
        {
            Destroy(runtimeFallbackMaterial);
            runtimeFallbackMaterial = null;
            ownsFallbackMaterial = false;
        }
    }

    private void SpawnBall()
    {
        // 球体生成
        GameObject ball = GameObject.CreatePrimitive(
            PrimitiveType.Sphere
        );
        ball.transform.localScale = new Vector3(spawnScale, spawnScale, spawnScale);

        Material resolvedMaterial = ResolveBallMaterial();
        if (resolvedMaterial != null && ball.TryGetComponent<Renderer>(out Renderer ballRenderer))
        {
            ballRenderer.sharedMaterial = resolvedMaterial;
        }

        Vector3 fallDirection = GetFallDirection();
        Vector3 horizontalOffset = Vector3.zero;
        if (Mathf.Abs(dropAngle) > 0.01f)
        {
            Vector3 horizontalDir = new Vector3(fallDirection.x, 0f, fallDirection.z);
            if (horizontalDir.sqrMagnitude > 0.0001f)
            {
                horizontalDir.Normalize();
                float offsetDistance = Mathf.Tan(Mathf.Abs(dropAngle) * Mathf.Deg2Rad) * (spawnHeight * 0.5f);
                horizontalOffset = -horizontalDir * offsetDistance;
            }
        }

        // ランダムな位置
        ball.transform.position = new Vector3(
            spawnCenter.x + Random.Range(-rangeX, rangeX),
            spawnCenter.y + spawnHeight,
            spawnCenter.z + Random.Range(-rangeZ, rangeZ)
        ) + horizontalOffset;

        // Rigidbody
        Rigidbody rb = ball.AddComponent<Rigidbody>();
        if (Mathf.Abs(dropAngle) > 0.01f)
        {
            rb.linearVelocity = fallDirection * dropSpeed;
        }

        // AudioSource
        AudioSource audioSource = ball.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;

        // 衝突検知・消滅制御
        BallCollision collision = ball.AddComponent<BallCollision>();
        audioSource.pitch += Random.Range(0f, audioPitchRandomize);
        collision.audioSource = audioSource;
        collision.impactSounds = GetActiveImpactSounds();
        collision.destroyBelowY = destroyBelowY;
        collision.shrinkDelayAfterHit = shrinkDelayAfterHit;
        collision.shrinkDuration = shrinkDuration;
        collision.maxLifetime = ballLifetime;
    }

    private Material ResolveBallMaterial()
    {
        if (ballMaterial != null)
        {
            return ballMaterial;
        }

        if (runtimeFallbackMaterial != null)
        {
            return runtimeFallbackMaterial;
        }

        RenderPipelineAsset pipeline = GraphicsSettings.currentRenderPipeline;
        if (pipeline != null && pipeline.defaultMaterial != null)
        {
            runtimeFallbackMaterial = pipeline.defaultMaterial;
            ownsFallbackMaterial = false;
            return runtimeFallbackMaterial;
        }

        Shader urpLitShader = Shader.Find("Universal Render Pipeline/Lit")
            ?? Shader.Find("Universal Render Pipeline/Simple Lit")
            ?? Shader.Find("Universal Render Pipeline/Unlit");

        if (urpLitShader != null)
        {
            runtimeFallbackMaterial = new Material(urpLitShader);
            ownsFallbackMaterial = true;
            return runtimeFallbackMaterial;
        }

        return null;
    }

    private AudioClip[] GetActiveImpactSounds()
    {
        if (soundSets != null && soundSets.Length > 0)
        {
            int index = Mathf.Clamp(currentSoundSetIndex, 0, soundSets.Length - 1);
            SoundSet selected = soundSets[index];
            if (selected != null && selected.clips != null && selected.clips.Length > 0)
            {
                return selected.clips;
            }
        }

        return new[]
        {
            impactSound1,
            impactSound2,
            impactSound3,
            impactSound4,
            impactSound5,
            impactSound6,
            impactSound7,
            impactSound8,
            impactSound9
        };
    }

    private Vector3 GetFallDirection()
    {
        if (Mathf.Abs(dropAngle) <= 0.01f)
        {
            return Vector3.down;
        }

        Vector3 forwardAxis = Vector3.forward;
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            Vector3 camForward = mainCamera.transform.forward;
            camForward.y = 0f;
            if (camForward.sqrMagnitude > 0.0001f)
            {
                forwardAxis = camForward.normalized;
            }
        }

        return (Quaternion.AngleAxis(dropAngle, forwardAxis) * Vector3.down).normalized;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.8f);
        Vector3 center = new Vector3(spawnCenter.x, spawnCenter.y + spawnHeight, spawnCenter.z);
        Vector3 size = new Vector3(rangeX * 2f, 0.1f, rangeZ * 2f);
        Gizmos.DrawWireCube(center, size);
        Gizmos.DrawSphere(center, 0.3f);
    }
}

public class BallCollision : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] impactSounds;
    public float destroyBelowY = -30.0f;
    public float shrinkDelayAfterHit = 0.15f;
    public float shrinkDuration = 0.35f;
    public float maxLifetime = 8.0f;

    private bool isDisappearing;
    private float aliveTimer;

    private void Update()
    {
        if (isDisappearing)
        {
            return;
        }

        if (transform.position.y <= destroyBelowY)
        {
            StartDisappear(0f);
            return;
        }

        if (maxLifetime > 0f)
        {
            aliveTimer += Time.deltaTime;
            if (aliveTimer >= maxLifetime)
            {
                StartDisappear(0f);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        PlayImpactSound(collision.relativeVelocity.magnitude);

        // 他の球体同士の接触では消さず、地形などの当たり判定に当たったときに消滅を開始
        if (!isDisappearing && collision.gameObject.GetComponent<BallCollision>() == null)
        {
            StartDisappear(shrinkDelayAfterHit);
        }
    }

    private void PlayImpactSound(float impact)
    {
        if (impact < 1.0f || audioSource == null || impactSounds == null)
            return;

        int availableSoundCount = 0;
        foreach (AudioClip impactSound in impactSounds)
        {
            if (impactSound != null)
                availableSoundCount++;
        }

        if (availableSoundCount == 0)
            return;

        int selectedSoundIndex = Random.Range(0, availableSoundCount);
        foreach (AudioClip impactSound in impactSounds)
        {
            if (impactSound == null)
                continue;

            if (selectedSoundIndex == 0)
            {
                audioSource.PlayOneShot(impactSound);
                return;
            }

            selectedSoundIndex--;
        }
    }

    private void StartDisappear(float delay)
    {
        if (isDisappearing)
        {
            return;
        }

        isDisappearing = true;
        StartCoroutine(ShrinkAndDestroyRoutine(delay));
    }

    private IEnumerator ShrinkAndDestroyRoutine(float delay)
    {
        if (delay > 0f)
        {
            yield return new WaitForSeconds(delay);
        }

        Vector3 startScale = transform.localScale;
        float duration = Mathf.Max(0.01f, shrinkDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = t * t * (3f - 2f * t);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, eased);
            yield return null;
        }

        transform.localScale = Vector3.zero;

        // 見た目と当たり判定を無効化し、効果音が鳴り終わってから破棄する
        if (TryGetComponent<Renderer>(out Renderer rend))
        {
            rend.enabled = false;
        }

        if (TryGetComponent<Collider>(out Collider col))
        {
            col.enabled = false;
        }

        if (TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.isKinematic = true;
        }

        float soundWaitTimeout = 3.0f;
        float waited = 0f;
        while (audioSource != null && audioSource.isPlaying && waited < soundWaitTimeout)
        {
            waited += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}

[System.Serializable]
public class SoundSet
{
    public string name;
    public AudioClip[] clips;
}