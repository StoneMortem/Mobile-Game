using UnityEngine;
using UnityEngine.SceneManagement;
public class AudioManager : MonoBehaviour
{
   [Header("Audio Source")]
   [SerializeField] AudioSource musicSource;
   [SerializeField] AudioSource SFXSource;

    [Header("Audio Clip")]
    public AudioClip main_menu_m;
    public AudioClip smoke_s;
    public AudioClip freeze_s;
    public AudioClip fireball_s;
    public AudioClip dungeon_fail_s;
    public AudioClip dungeon_complete_s;
    public AudioClip enemy_death_s;
    public AudioClip player_death_s;
    public AudioClip coin_collection_s;
    public AudioClip buying_s;
    public AudioClip boss_dungeon_m;
    public AudioClip dungeon_m;
    public AudioClip shop_m;

    public static AudioManager Instance;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            musicSource = GetComponent<AudioSource>();
            musicSource.loop = true;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    void PlayMusicForScene(string sceneName)
    {
        AudioClip clipToPlay = null;

        switch(sceneName)
        {
            case "Main Menu":
                clipToPlay = main_menu_m;
                break;

            case "Test Player Movement":
                clipToPlay = dungeon_m;
                break;

            case "Upgrades, Shop & Coins":
                clipToPlay = shop_m;
                break;

            default:
                musicSource.Stop();
                    return;
        }

        if(clipToPlay != null && musicSource.clip != clipToPlay)
        {
            musicSource.clip = clipToPlay;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}
