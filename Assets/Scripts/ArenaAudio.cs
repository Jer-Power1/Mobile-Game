using UnityEngine;

public enum Cue { Gem, Heal, Upgrade, Level, Hurt, Hit, Death, Boss, Bolt, Shard, Break, Pulse, Lance, Menu, Win, Loss, Warden }

public sealed class ArenaAudio : MonoBehaviour
{
    private const string SoundKey = "ArcaneSurvivor_Sound";
    private static ArenaAudio instance;
    private readonly AudioSource[] voices = new AudioSource[6];
    private AudioSource music;
    private AudioClip[] clips;
    private float[] nextPlay;
    private bool enabledMix;
    public static bool SoundOn => instance != null && instance.enabledMix;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
        if (instance != null) return;
        var host = new GameObject("Arena audio");
        DontDestroyOnLoad(host);
        instance = host.AddComponent<ArenaAudio>();
        instance.Initialize();
    }

    private void Initialize()
    {
        enabledMix = PlayerPrefs.GetInt(SoundKey, 1) == 1;
        string[] names = System.Enum.GetNames(typeof(Cue));
        clips = new AudioClip[names.Length];
        nextPlay = new float[names.Length];
        for (int i = 0; i < names.Length; i++)
            clips[i] = Resources.Load<AudioClip>("Audio/" + names[i]);
        for (int i = 0; i < voices.Length; i++)
        {
            voices[i] = gameObject.AddComponent<AudioSource>();
            voices[i].playOnAwake = false;
        }
        music = gameObject.AddComponent<AudioSource>();
        music.clip = Resources.Load<AudioClip>("Audio/Moonfall");
        music.volume = .115f;
        music.loop = true;
        music.playOnAwake = false;
        if (enabledMix) music.Play();
    }

    public static void Toggle()
    {
        if (instance == null) return;
        instance.enabledMix = !instance.enabledMix;
        PlayerPrefs.SetInt(SoundKey, instance.enabledMix ? 1 : 0);
        PlayerPrefs.Save();
        if (instance.enabledMix) { instance.music.Play(); Play(Cue.Menu); }
        else
        {
            instance.music.Stop();
            foreach (var voice in instance.voices) voice.Stop();
        }
    }

    public static void Play(Cue cue)
    {
        if (SoundOn) instance.Emit(cue);
    }

    private void Emit(Cue cue)
    {
        int index = (int)cue;
        float now = Time.unscaledTime;
        if (now < nextPlay[index] || clips[index] == null) return;
        bool combat = cue == Cue.Hit || cue == Cue.Bolt || cue == Cue.Shard || cue == Cue.Death || cue == Cue.Break;
        nextPlay[index] = now + (combat ? .13f : .07f);
        // Keep two channels available for player feedback during a crowded fight.
        int from = combat ? 0 : 4;
        int count = combat ? 4 : voices.Length;
        AudioSource voice = null;
        for (int i = 0; i < count; i++)
        {
            var candidate = voices[(from + i) % voices.Length];
            if (!candidate.isPlaying) { voice = candidate; break; }
        }
        if (voice == null)
        {
            if (combat || cue == Cue.Gem) return;
            voice = voices[4];
        }
        voice.clip = clips[index];
        voice.volume = combat ? .095f : cue == Cue.Gem ? .13f : .24f;
        voice.Play();
    }
}
