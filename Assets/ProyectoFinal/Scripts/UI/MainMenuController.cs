using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>
/// Controlador del menú principal en UI Toolkit sobre la escena 3D.
/// Gestiona paneles, sliders, transición de cámara y activación del jugador.
/// </summary>
[DisallowMultipleComponent]
public class MainMenuController : MonoBehaviour
{
    public AudioSettingsManager audioSettings;
    public Camera menuCamera;
    public Camera playerCamera;
    public MenuCameraSway menuSway;
    public CapsuleWalkerController walker;
    public UIDocument document;
    public float transitionDuration = 1.2f;

    VisualElement root;
    VisualElement mainPanel;
    VisualElement optionsPanel;
    Button playButton;
    Button optionsButton;
    Button quitButton;
    Button backButton;
    Slider musicSlider;
    Slider sfxSlider;
    Label musicLabel;
    Label sfxLabel;

    InputAction escapeAction;
    Vector3 menuHomePosition;
    Quaternion menuHomeRotation;
    bool bound;
    bool exploring;
    bool transitioning;

    void Awake()
    {
        document = GetComponent<UIDocument>();
        audioSettings = GetComponent<AudioSettingsManager>();
        menuCamera = FindCamera("MainMenuCamera");
        playerCamera = FindCamera("Main Camera");
        walker = Object.FindFirstObjectByType<CapsuleWalkerController>();

        if (menuCamera != null)
        {
            menuSway = menuCamera.GetComponent<MenuCameraSway>();
            menuHomePosition = menuCamera.transform.position;
            menuHomeRotation = menuCamera.transform.rotation;
        }

        escapeAction = new InputAction(
            "EscapeToMenu", InputActionType.Button, "<Keyboard>/escape");
        escapeAction.performed += OnEscapePerformed;
    }

    void OnEnable()
    {
        StartCoroutine(BindWhenReady());
    }

    void OnDisable()
    {
        Unbind();
        escapeAction.Disable();
    }

    IEnumerator BindWhenReady()
    {
        yield return null;

        if (document == null)
            yield break;

        while (document.rootVisualElement == null)
            yield return null;

        Bind();
        ShowMenuImmediate();
    }

    void Bind()
    {
        if (bound || document == null)
            return;

        root = document.rootVisualElement;
        if (root == null)
            return;

        root.pickingMode = PickingMode.Ignore;

        mainPanel = root.Q<VisualElement>("MainPanel");
        optionsPanel = root.Q<VisualElement>("OptionsPanel");
        playButton = root.Q<Button>("btn-jugar");
        optionsButton = root.Q<Button>("btn-opciones");
        quitButton = root.Q<Button>("btn-salir");
        backButton = root.Q<Button>("btn-volver");
        musicSlider = root.Q<Slider>("slider-musica");
        sfxSlider = root.Q<Slider>("slider-sonido");
        musicLabel = root.Q<Label>("lbl-musica");
        sfxLabel = root.Q<Label>("lbl-sonido");

        if (!HasRequiredElements())
            return;

        playButton.clicked += OnPlayClicked;
        optionsButton.clicked += OnOptionsClicked;
        quitButton.clicked += OnQuitClicked;
        backButton.clicked += OnBackClicked;
        musicSlider.RegisterValueChangedCallback(OnMusicChanged);
        sfxSlider.RegisterValueChangedCallback(OnSfxChanged);

        bound = true;
        RefreshSliderValues();
    }

    bool HasRequiredElements()
    {
        return mainPanel != null && optionsPanel != null && playButton != null
            && optionsButton != null && quitButton != null && backButton != null
            && musicSlider != null && sfxSlider != null
            && musicLabel != null && sfxLabel != null;
    }

    void Unbind()
    {
        if (!bound)
            return;

        playButton.clicked -= OnPlayClicked;
        optionsButton.clicked -= OnOptionsClicked;
        quitButton.clicked -= OnQuitClicked;
        backButton.clicked -= OnBackClicked;
        musicSlider.UnregisterValueChangedCallback(OnMusicChanged);
        sfxSlider.UnregisterValueChangedCallback(OnSfxChanged);
        bound = false;
    }

    void RefreshSliderValues()
    {
        float music = audioSettings != null ? audioSettings.MusicVolume : 0.8f;
        float sfx = audioSettings != null ? audioSettings.SfxVolume : 0.8f;

        musicSlider.SetValueWithoutNotify(music);
        sfxSlider.SetValueWithoutNotify(sfx);
        UpdateVolumeLabel(musicLabel, music);
        UpdateVolumeLabel(sfxLabel, sfx);
    }

    void OnPlayClicked()
    {
        if (transitioning)
            return;

        if (root != null)
            root.style.display = DisplayStyle.None;

        if (menuSway != null)
            menuSway.enabled = false;

        StartCoroutine(TransitionToPlayer());
    }

    IEnumerator TransitionToPlayer()
    {
        transitioning = true;

        if (menuCamera == null || playerCamera == null || walker == null)
        {
            FinishTransition();
            yield break;
        }

        Vector3 startPosition = menuCamera.transform.position;
        Quaternion startRotation = menuCamera.transform.rotation;
        Vector3 endPosition = playerCamera.transform.position;
        Quaternion endRotation = playerCamera.transform.rotation;

        float elapsed = 0.0f;
        while (elapsed < transitionDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0.0f, 1.0f, Mathf.Clamp01(elapsed / transitionDuration));
            menuCamera.transform.SetPositionAndRotation(
                Vector3.Lerp(startPosition, endPosition, t),
                Quaternion.Slerp(startRotation, endRotation, t));
            yield return null;
        }

        FinishTransition();
    }

    void FinishTransition()
    {
        if (menuCamera != null)
            menuCamera.enabled = false;
        if (playerCamera != null)
            playerCamera.enabled = true;

        if (walker != null)
        {
            Vector3 euler = playerCamera != null
                ? playerCamera.transform.eulerAngles
                : new Vector3(18.0f, 90.0f, 0.0f);
            float pitchAngle = euler.x > 180.0f ? euler.x - 360.0f : euler.x;
            walker.ResetView(euler.y, pitchAngle);
            walker.enabled = true;
        }

        LockCursor();
        exploring = true;
        transitioning = false;
        escapeAction.Enable();
    }

    void OnEscapePerformed(InputAction.CallbackContext context)
    {
        ShowMenu();
    }

    void ShowMenu()
    {
        if (transitioning || !exploring)
            return;

        StopAllCoroutines();
        ShowMenuImmediate();
    }

    void ShowMenuImmediate()
    {
        if (root != null)
            root.style.display = DisplayStyle.Flex;

        ShowMainPanel();
        UnlockCursor();

        if (walker != null)
            walker.enabled = false;
        if (playerCamera != null)
            playerCamera.enabled = false;

        if (menuCamera != null)
        {
            menuCamera.enabled = true;
            menuCamera.transform.SetPositionAndRotation(menuHomePosition, menuHomeRotation);
        }

        if (menuSway != null)
            menuSway.enabled = true;

        exploring = false;
        transitioning = false;
        escapeAction.Disable();
    }

    void OnOptionsClicked()
    {
        ShowOptionsPanel();
    }

    void OnBackClicked()
    {
        ShowMainPanel();
    }

    void ShowOptionsPanel()
    {
        if (mainPanel != null)
            mainPanel.style.display = DisplayStyle.None;
        if (optionsPanel != null)
            optionsPanel.style.display = DisplayStyle.Flex;
    }

    void ShowMainPanel()
    {
        if (mainPanel != null)
            mainPanel.style.display = DisplayStyle.Flex;
        if (optionsPanel != null)
            optionsPanel.style.display = DisplayStyle.None;
    }

    void OnQuitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void OnMusicChanged(ChangeEvent<float> change)
    {
        UpdateVolumeLabel(musicLabel, change.newValue);
        if (audioSettings != null)
            audioSettings.SetMusicVolume(change.newValue);
    }

    void OnSfxChanged(ChangeEvent<float> change)
    {
        UpdateVolumeLabel(sfxLabel, change.newValue);
        if (audioSettings != null)
            audioSettings.SetSfxVolume(change.newValue);
    }

    static void UpdateVolumeLabel(Label label, float value)
    {
        if (label != null)
            label.text = value.ToString("0.00", CultureInfo.InvariantCulture);
    }

    static Camera FindCamera(string objectName)
    {
        GameObject go = GameObject.Find(objectName);
        return go != null ? go.GetComponent<Camera>() : null;
    }

    static void LockCursor()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        UnityEngine.Cursor.visible = false;
    }

    static void UnlockCursor()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
    }
}
