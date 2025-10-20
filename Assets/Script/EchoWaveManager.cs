using System.Collections.Generic;
using UnityEngine;


[DefaultExecutionOrder(-100)]

public class EchoWaveManager : MonoBehaviour
{
    public static EchoWaveManager Instance { get; private set; }

    public enum EchoWaveKind { Gameplay = 0, Visual = 1 }

    [Header("Limits & Defaults")]
    [Range(1, 64)] public int maxWaves = 32;
    public float defaultSpeed = 5f;      // Très lent, mais visible
    public float defaultWidth = 0.3f;      // Front net et étroit
    public float defaultDuration = 5.0f;   // Durée d’affichage de l’onde

    struct Wave
    {
        public Vector3 pos;
        public float startTime;
        public float speed;
        public float width;
        public float duration;
        public float intensity;
        public EchoWaveKind kind;
    }

    readonly List<Wave> waves = new();

    // Buffers envoyés au shader
    static readonly int _WaveCountID = Shader.PropertyToID("_Echo_WaveCount");
    static readonly int _WavePosID = Shader.PropertyToID("_Echo_WavePos");   // Vector4: xyz pos, w startTime
    static readonly int _WaveData1ID = Shader.PropertyToID("_Echo_WaveData1"); // Vector4: x speed, y width, z duration, w intensity
    Vector4[] posBuf;
    Vector4[] data1Buf;

    EchoEnemy[] enemies;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        posBuf = new Vector4[maxWaves];
        data1Buf = new Vector4[maxWaves];

        enemies = FindObjectsByType<EchoEnemy>(FindObjectsSortMode.None);
    }

    void LateUpdate()
    {
        float t = Time.time;
        // purge les ondes expirées
        for (int i = waves.Count - 1; i >= 0; i--)
        {
            if (t - waves[i].startTime > waves[i].duration) waves.RemoveAt(i);
        }

        int count = Mathf.Min(waves.Count, maxWaves);
        for (int i = 0; i < count; i++)
        {
            var w = waves[i];
            posBuf[i] = new Vector4(w.pos.x, w.pos.y, w.pos.z, w.startTime);
            data1Buf[i] = new Vector4(w.speed, w.width, w.duration, w.intensity);
        }

        Shader.SetGlobalInt(_WaveCountID, count);
        Shader.SetGlobalVectorArray(_WavePosID, posBuf);
        Shader.SetGlobalVectorArray(_WaveData1ID, data1Buf);

        DetectEnemiesInWaves();
    }

    public void EmitWave(Vector3 position, float intensity = 1f, float? speed = null, float? width = null, float? duration = null, EchoWaveKind? kind = null)
    {
        var s = speed ?? defaultSpeed;
        var w = width ?? defaultWidth;
        var d = duration ?? defaultDuration;
        var k = kind ?? EchoWaveKind.Gameplay; // <-- sécurisation

        if (waves.Count >= maxWaves) waves.RemoveAt(0);
        waves.Add(new Wave
        {
            pos = position,
            startTime = Time.time,
            speed = s,
            width = w,
            duration = d,
            intensity = Mathf.Clamp01(intensity),
            kind = k
        });
    }



    public void EmitDefaultWave(Vector3 position, float intensity = 1f, EchoWaveKind kind = EchoWaveKind.Gameplay)
    {
        EmitWave(position, intensity, null, null, null, kind);
    }

    void DetectEnemiesInWaves()
    {
        if (enemies == null || enemies.Length == 0) return;

        float time = Time.time;

        foreach (var enemy in enemies)
        {
            Vector3 enemyPos = enemy.transform.position;

            foreach (var wave in waves)
            {
                // Seules les ondes de gameplay doivent alerter l’ennemi
                if (wave.kind != EchoWaveKind.Gameplay)
                    continue;

                float age = time - wave.startTime;
                if (age < 0 || age > wave.duration)
                    continue;

                float radius = age * wave.speed;
                float distance = Vector3.Distance(enemyPos, wave.pos);

                // L'ennemi est sur le front de l'onde
                if (Mathf.Abs(distance - radius) < wave.width * 0.5f)
                {
                    enemy.TriggerWaveReaction(wave.pos); // L’ennemi entend le joueur
                    break; // Une onde suffit
                }
            }
        }
    }





}
