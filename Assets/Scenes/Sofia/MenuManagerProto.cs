using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MenuManagerProto : MonoBehaviour
{
    [Header("Menu")]
    [Tooltip("L'objet qui contient tout le menu, caché pendant la vidéo. Si vide, c'est Cartes Menu qui est caché.")]
    [SerializeField] private GameObject menuRoot;
    [SerializeField] private GameObject panelSettings;
    [SerializeField] private GameObject cartesMenu;

    [Header("Vidéo d'intro")]
    [SerializeField] private VideoPlayer videoPlayer;
    [Tooltip("Optionnel : l'objet qui affiche la vidéo (RawImage), caché à la fin de la vidéo.")]
    [SerializeField] private GameObject ecranVideo;

    [Header("Scène du jeu")]
    [Tooltip("Nom exact de la scène du jeu (elle doit être dans les Build Profiles).")]
    [SerializeField] private string sceneJeu = "DEMO";

    private bool introFinie;

    private GameObject RacineMenu => menuRoot != null ? menuRoot : cartesMenu;

    private void Start()
    {
        if (videoPlayer == null)
        {
            ShowMenu();
            return;
        }

        if (RacineMenu != null)
        {
            RacineMenu.SetActive(false);
        }

        if (panelSettings != null)
        {
            panelSettings.SetActive(false);
        }

        if (ecranVideo != null)
        {
            ecranVideo.SetActive(true);
        }

        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.isLooping = false;
        videoPlayer.Play();
    }

    private void Update()
    {
        if (introFinie)
        {
            return;
        }

        if (SkipPressed())
        {
            SkipVideo();
        }
    }

    private bool SkipPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Space);
#endif
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        ShowMenu();
    }

    private void SkipVideo()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }

        ShowMenu();
    }

    private void ShowMenu()
    {
        if (introFinie)
        {
            return;
        }

        introFinie = true;

        if (ecranVideo != null)
        {
            ecranVideo.SetActive(false);
        }

        if (RacineMenu != null)
        {
            RacineMenu.SetActive(true);
        }

        if (cartesMenu != null)
        {
            cartesMenu.SetActive(true);
        }

        if (panelSettings != null)
        {
            panelSettings.SetActive(false);
        }
    }

    public void NewPart()
    {
        SceneManager.LoadScene(sceneJeu);
    }

    public void Continue()
    {
        SceneManager.LoadScene(sceneJeu);
    }

    public void OpenSettings()
    {
        panelSettings.SetActive(true);
        cartesMenu.SetActive(false);
    }

    public void ShutSettings()
    {
        panelSettings.SetActive(false);
        cartesMenu.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}

