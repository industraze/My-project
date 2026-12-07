using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PlayableDirector))]
public sealed class LevelIntroSaiganov : MonoBehaviour
{
    [SerializeField] private FirstPersonController player;
    [SerializeField] private Camera gameplayCamera;

    private static bool shownForCurrentLevel;
    private PlayableDirector director;
    private bool playingIntro;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession()
    {
        shownForCurrentLevel = false;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // RestartOnFall reloads the same scene; a new visit from the menu plays the intro again.
        if (scene.name == "MainMenu")
            shownForCurrentLevel = false;
    }

    private void Start()
    {
        director = GetComponent<PlayableDirector>();
        if (shownForCurrentLevel || director.playableAsset == null)
            return;

        shownForCurrentLevel = true;
        playingIntro = true;
        player.enabled = false;
        gameplayCamera.enabled = false;
        director.stopped += FinishIntro;
        director.Play();
    }

    private void Update()
    {
        if (playingIntro && Time.timeScale > 0f && Keyboard.current?.enterKey.wasPressedThisFrame == true)
            director.Stop();
    }

    private void FinishIntro(PlayableDirector source)
    {
        source.stopped -= FinishIntro;
        playingIntro = false;
        if (gameplayCamera != null)
            gameplayCamera.enabled = true;
        if (player != null)
            player.enabled = true;
    }

    private void OnDisable()
    {
        if (playingIntro)
            director.Stop();
    }
}
