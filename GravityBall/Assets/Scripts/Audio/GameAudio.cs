using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Plays all sounds and music. To use your own sounds, drop them into the slots
// of Assets/Resources/GameAudio.
public class GameAudio : MonoBehaviour, IObserver
{
    private const float FadePerSecond = 1.5f;
    // Quieter music while the win or lose tune plays and the end menu is open
    private const float MusicAfterLevel = 0.3f;
    private const float FullRollSpeed = 6f;

    private static GameAudio s_instance;

    [Header("Music")]
    [SerializeField] private AudioClip m_menuMusic;
    [SerializeField] private AudioClip m_levelMusic;
    [Header("Sounds")]
    [SerializeField] private AudioClip m_click;
    [SerializeField] private AudioClip m_coin;
    [SerializeField] private AudioClip m_jump;
    [SerializeField] private AudioClip m_land;
    [SerializeField] private AudioClip m_roll;
    [SerializeField] private AudioClip m_fall;
    [SerializeField] private AudioClip m_explosion;
    [SerializeField] private AudioClip m_win;
    [SerializeField] private AudioClip m_lose;
    [SerializeField] private AudioClip m_unlock;
    [SerializeField] private AudioClip m_denied;
    [Header("Players")]
    [SerializeField] private AudioSource m_music;
    [SerializeField] private AudioSource m_sounds;
    [SerializeField] private AudioSource m_rolling;

    private AudioClip m_nextMusic;
    private float m_musicFade;
    private bool m_levelEnded;
    private Rigidbody m_ball;
    private bool m_onGround;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        s_instance = Instantiate(Resources.Load<GameAudio>("GameAudio"));
        DontDestroyOnLoad(s_instance.gameObject);
    }

    // Popups created while playing call this so their buttons click too
    public static void AddClicks(GameObject root)
    {
        foreach (Button button in root.GetComponentsInChildren<Button>(true))
        {
            // Jumping has its own sound
            if (button.GetComponent<JumpButton>() == null)
                button.onClick.AddListener(PlayClick);
        }
    }

    public static void FollowBall(Rigidbody ball)
    {
        s_instance.m_ball = ball;
    }

    private static void PlayClick()
    {
        s_instance.Play(s_instance.m_click);
    }

    private void Awake()
    {
        Sender.OnParamsEvent += OnObserved;
        SceneManager.sceneLoaded += OnSceneLoaded;
        m_rolling.clip = m_roll;
        m_rolling.volume = 0f;
    }

    private void OnDestroy()
    {
        Sender.OnParamsEvent -= OnObserved;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            AddClicks(root);
        }

        if (scene.name == "MainMenu")
        {
            m_levelEnded = false;
            m_nextMusic = m_menuMusic;
        }
        else if (scene.name.StartsWith("Level_"))
        {
            m_levelEnded = false;
            m_nextMusic = m_levelMusic;
        }
    }

    public void OnObserved(params object[] args)
    {
        switch (args[0].ToString())
        {
            case "CanJump":
                m_onGround = (bool)args[1];
                break;
            case "Jumped":
                Play(m_jump);
                break;
            case "BallLanded":
                Play(m_land, (float)args[1]);
                break;
            case "CoinPicked":
                Play(m_coin);
                break;
            case "BallBought":
                Play(m_unlock);
                break;
            case "TooFewCoins":
                Play(m_denied);
                break;
            case "RespawnBall":
                // The ball can still fall after the level is over
                if (!m_levelEnded)
                    Play(args[1].ToString() == "Bomb" ? m_explosion : m_fall);
                break;
            case "PlayerWon":
                EndLevel(m_win, 0f);
                break;
            case "GameEnd":
                EndLevel(m_lose, 0.6f);
                break;
        }
    }

    private void EndLevel(AudioClip tune, float delay)
    {
        if (m_levelEnded)
            return;

        m_levelEnded = true;
        StartCoroutine(PlayLater(tune, delay));
    }

    private IEnumerator PlayLater(AudioClip clip, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        Play(clip);
    }

    private void Play(AudioClip clip, float volume = 1f)
    {
        if (clip != null && SaveSystem.CurrentSave != null)
            m_sounds.PlayOneShot(clip, volume * SaveSystem.CurrentSave.SoundVolume);
    }

    private void Update()
    {
        if (SaveSystem.CurrentSave == null)
            return;

        UpdateMusic();
        UpdateRolling();
    }

    private void UpdateMusic()
    {
        bool changing = m_music.clip != m_nextMusic;
        float target = changing ? 0f : m_levelEnded ? MusicAfterLevel : 1f;
        m_musicFade = Mathf.MoveTowards(m_musicFade, target, FadePerSecond * Time.unscaledDeltaTime);
        m_music.volume = m_musicFade * SaveSystem.CurrentSave.MusicVolume;

        if (changing && m_musicFade == 0f)
        {
            m_music.clip = m_nextMusic;
            m_music.Play();
        }
    }

    private void UpdateRolling()
    {
        float speed = 0f;
        if (m_ball != null && m_onGround && !m_levelEnded && Time.timeScale > 0f)
        {
            Vector3 velocity = m_ball.linearVelocity;
            speed = Mathf.Clamp01(new Vector2(velocity.x, velocity.z).magnitude / FullRollSpeed);
        }

        float volume = speed * SaveSystem.CurrentSave.SoundVolume;
        m_rolling.volume = Mathf.MoveTowards(m_rolling.volume, volume, 5f * Time.unscaledDeltaTime);
        m_rolling.pitch = 0.75f + 0.5f * speed;

        if (m_rolling.volume > 0f && !m_rolling.isPlaying)
            m_rolling.Play();
        else if (m_rolling.volume == 0f && m_rolling.isPlaying)
            m_rolling.Stop();
    }
}
