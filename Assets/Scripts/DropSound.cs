using UnityEngine;

public class BallDrop : MonoBehaviour
{
    [Header("音源設定")]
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

    [Header("生成設定")]
    [SerializeField] private float spawnInterval = 1.0f;
    [SerializeField] private float spawnIntervalRandomize = 0.1f;
    [SerializeField] private float spawnHeight = 5.0f;
    [SerializeField] private float spawnScale = 0.5f;

    [Header("生成範囲")]
    [SerializeField] private float rangeX = 5.0f;
    [SerializeField] private float rangeZ = 5.0f;

    private float timer;
    private float nextRandomDelay = 0f;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval + spawnIntervalRandomize)
        {
            timer = 0f;
            nextRandomDelay = Random.Range(0f, spawnIntervalRandomize);
            SpawnBall();
        }
    }

    private void SpawnBall()
    {
        // 球体生成
        GameObject ball = GameObject.CreatePrimitive(
            PrimitiveType.Sphere
        );
        ball.transform.localScale = new Vector3(spawnScale, spawnScale, spawnScale);

        // ランダムな位置
        ball.transform.position = new Vector3(
            Random.Range(-rangeX, rangeX),
            spawnHeight,
            Random.Range(-rangeZ, rangeZ)
        );

        // Rigidbody
        ball.AddComponent<Rigidbody>();

        // AudioSource
        AudioSource audioSource = ball.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;

        // 衝突検知
        BallCollision collision = ball.AddComponent<BallCollision>();
        audioSource.pitch += Random.Range(0f, audioPitchRandomize);
        collision.audioSource = audioSource;
        collision.impactSounds = new[]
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
}

public class BallCollision : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip[] impactSounds;

    private void OnCollisionEnter(Collision collision)
    {
        float impact = collision.relativeVelocity.magnitude;

        if (impact < 1.0f)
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
}