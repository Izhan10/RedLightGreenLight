using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class Girl : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] AudioSource girlSingingAudioSource;
    [SerializeField] AudioSource rotationAudioSource;
    [SerializeField] AudioClip girlsinging;
    [SerializeField] AudioClip rotateSoundClip;

    [Header("Game Settings")]
    [SerializeField] float totalTime = 70f;
    [SerializeField] float breakTime = 2.5f;

    float initialSoundDuration = 5f;
    readonly float finalSoundDuration = 2.5f;

    float elapsedTime = 0f;
    bool isPlaying = false;
    Coroutine killCoroutine = null;

    Player player;
    Transform head;
    bool scanning = false;
    bool gameEnded = false;
    List<NPC> npcs = new List<NPC>();

    // Runtime AudioSources to bypass Animation interference
    private AudioSource runtimeSingingSource;
    private AudioSource runtimeRotationSource;

    void OnEnable()
    {
        EventManager.Instance.Subscribe("PlayerWon", OnPlayerWon);
    }

    void OnDisable()
    {
        EventManager.Instance.Unsubscribe("PlayerWon", OnPlayerWon);
    }

    void OnPlayerWon(object data)
    {
        gameEnded = true;
        StopAllCoroutines();
        if (runtimeSingingSource != null) runtimeSingingSource.Stop();
        if (runtimeRotationSource != null) runtimeRotationSource.Stop();
        Debug.Log("[Girl] Game ended - Player Won!");
    }

    void Awake()
    {
        if (girlSingingAudioSource == null || girlsinging == null || rotationAudioSource == null || rotateSoundClip == null)
        {
            Debug.LogError("Audio sources or Sound clips not assigned!");
            return;
        }

        // Create new AudioSources on THIS GameObject (Girl) to avoid them being disabled by animations on child objects
        runtimeSingingSource = gameObject.AddComponent<AudioSource>();
        runtimeSingingSource.clip = girlsinging;
        runtimeSingingSource.loop = false;
        runtimeSingingSource.playOnAwake = false;

        runtimeRotationSource = gameObject.AddComponent<AudioSource>();
        runtimeRotationSource.clip = rotateSoundClip;
        runtimeRotationSource.loop = false;
        runtimeRotationSource.playOnAwake = false;

        // DISABLE original sources to prevent double audio (e.g. from PlayOnAwake or Animation Events)
        if (girlSingingAudioSource != null)
        {
            girlSingingAudioSource.playOnAwake = false;
            girlSingingAudioSource.Stop();
            girlSingingAudioSource.enabled = false;
        }
        if (rotationAudioSource != null)
        {
            rotationAudioSource.playOnAwake = false;
            rotationAudioSource.Stop();
            rotationAudioSource.enabled = false;
        }

        head = transform.Find("DollHead");

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.GetComponent<Player>();
        }
        npcs.AddRange(GameObject.FindGameObjectsWithTag("NPC").Select(npc => npc.GetComponent<NPC>()));
    }

    void Update()
    {
        if (gameEnded) return;

        if (elapsedTime < totalTime)
        {
            elapsedTime += Time.deltaTime;
            float timeRemaining = Mathf.Max(0, totalTime - elapsedTime);
            EventManager.Instance.TriggerEvent("TimeUpdated", timeRemaining);

            if (!isPlaying)
            {
                killCoroutine = null;
                StartSingingCycle();
            }
        }
        else
        {
            gameEnded = true;
            killCoroutine = null;
            EventManager.Instance.TriggerEvent("TimerExpired");
        }

        if (scanning && player != null && !player.PlayerIsDead() && !player.HasWon)
        {
            if (player.IsMoving)
            {
                EventManager.Instance.TriggerEvent("PlayerKilled");
            }
            if (killCoroutine == null)
            {
                killCoroutine = StartCoroutine(KillNPCs(npcs.Where(npc => npc.IsMoving).ToList()));
            }
        }
    }

    IEnumerator KillNPCs(List<NPC> npcs)
    {
        foreach (var npc in npcs)
        {
            if (npc.PlayerIsDead()) continue;
            
            // 40% chance to die if caught moving, 60% chance to survive (lessen death rate)
            if (Random.value > 0.4f) continue;

            npc.KillPlayer();
            yield return new WaitForSeconds(Random.Range(0f, 0.4f));
        }
    }

    void StartSingingCycle()
    {
        isPlaying = true;
        EventManager.Instance.TriggerEvent("LightChanged", "Green");

        float currentSoundDuration = Mathf.Lerp(initialSoundDuration, finalSoundDuration, elapsedTime / totalTime);
        runtimeSingingSource.pitch = initialSoundDuration / currentSoundDuration;

        // Notify NPCs to start moving
        EventManager.Instance.TriggerEvent("GirlSinging", currentSoundDuration);

        StartCoroutine(PlaySingAndCycle(currentSoundDuration));
    }

    IEnumerator PlaySingAndCycle(float duration)
    {
        runtimeSingingSource.Play();
        
        yield return new WaitForSeconds(duration);

        runtimeSingingSource.Stop();
        EventManager.Instance.TriggerEvent("LightChanged", "Red");
        
        // Face the players (RotateBack = false) - Play Sound
        yield return StartCoroutine(RotateHead(false, true));
        
        yield return new WaitForSeconds(breakTime);

        // Face the tree (RotateBack = true) - NO Sound (Silent return)
        yield return StartCoroutine(RotateHead(true, false));
        
        isPlaying = false;
    }

    IEnumerator RotateHead(bool rotateBack, bool playSound)
    {
        if (playSound)
        {
            runtimeRotationSource.Play();
        }
        
        // Wait for the rotation animation to finish
        yield return StartCoroutine(RotateHeadOverTime(0.2f, rotateBack));

        // Start scanning immediately after rotation finishes (no wait for audio)
    }

    IEnumerator RotateHeadOverTime(float seconds, bool rotateBack)
    {
        float t = 0;
        Quaternion startRotation = head.rotation;
        Quaternion endRotation = Quaternion.Euler(0, rotateBack ? 0 : 180, 0);

        while (t < seconds)
        {
            t += Time.deltaTime;
            head.rotation = Quaternion.Slerp(startRotation, endRotation, t / seconds);
            yield return null;
        }
        scanning = !rotateBack;
    }
}
