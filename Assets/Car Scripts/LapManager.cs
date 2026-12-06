using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections;

public class LapManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject lapTextObject;
    public GameObject raceCompleteObject;
    public GameObject raceCompleteMenu;

    private Text lapTextComponent;

    [Header("Race Settings")]
    public int totalLaps = 3;
    private int currentLap = 0;
    private bool raceFinished = false;

    [Header("Input")]
    public InputActionAsset inputActions;
    private InputAction navigateUp;
    private InputAction navigateDown;
    private InputAction selectInput;

    private float lastNavTime = 0f;
    private float navCooldown = 0.5f;

    void Start()
    {
        if (lapTextObject != null)
            lapTextComponent = lapTextObject.GetComponent<Text>();

        if (raceCompleteObject != null)
            raceCompleteObject.SetActive(false);

        if (raceCompleteMenu != null)
            raceCompleteMenu.SetActive(false);

        UpdateLapText();

        // 🔧 Use your "CarControls" action map
        var carMap = inputActions.FindActionMap("CarControls", throwIfNotFound: true);
        navigateUp = carMap.FindAction("NavigateUp", throwIfNotFound: true);
        navigateDown = carMap.FindAction("NavigateDown", throwIfNotFound: true);
        selectInput = carMap.FindAction("Select", throwIfNotFound: true);

        navigateUp.Enable();
        navigateDown.Enable();
        selectInput.Enable();
    }

    void Update()
    {
        if (!raceFinished) return;

        bool shiftUpPressed = navigateUp != null && navigateUp.triggered;
        bool shiftDownPressed = navigateDown != null && navigateDown.triggered;
        bool confirmPressed = selectInput != null && selectInput.triggered;

        // --- Navigation with cooldown ---
        if (Time.unscaledTime - lastNavTime > navCooldown)
        {
            if (shiftUpPressed)
            {
                Debug.Log("Shift Up Pressed → Move Up");
                SelectNextButton(-1);
                lastNavTime = Time.unscaledTime;
            }
            else if (shiftDownPressed)
            {
                Debug.Log("Shift Down Pressed → Move Down");
                SelectNextButton(1);
                lastNavTime = Time.unscaledTime;
            }
        }

        // --- Confirm button ---
        if (confirmPressed)
        {
            GameObject selected = EventSystem.current.currentSelectedGameObject;
            if (selected != null)
            {
                Button btn = selected.GetComponent<Button>();
                if (btn != null)
                {
                    Debug.Log($"Confirming: {selected.name}");
                    btn.onClick.Invoke();
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (raceFinished || !other.CompareTag("Player"))
            return;

        currentLap++;

        if (currentLap >= totalLaps)
        {
            raceFinished = true;
            ShowRaceComplete();
        }

        UpdateLapText();
    }

    private void UpdateLapText()
    {
        if (lapTextComponent != null)
            lapTextComponent.text = $"Lap {currentLap} / {totalLaps}";
    }

    private void ShowRaceComplete()
    {
        StartCoroutine(ShowRaceCompleteWithDelay());
    }

    private IEnumerator ShowRaceCompleteWithDelay()
    {
        yield return new WaitForSeconds(2f);

        if (lapTextObject != null)
            lapTextObject.SetActive(false);

        if (raceCompleteObject != null)
            raceCompleteObject.SetActive(true);

        if (raceCompleteMenu != null)
            raceCompleteMenu.SetActive(true);

        // Pause the game
        Time.timeScale = 0f;

        // Wait one frame so the UI updates fully before setting selection
        yield return null;

        Button firstButton = raceCompleteMenu.GetComponentInChildren<Button>();
        if (firstButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null); // clear old
            EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
            Debug.Log($"Selected button: {firstButton.name}");
        }
    }

    private void SelectNextButton(int direction)
    {
        Button[] buttons = raceCompleteMenu.GetComponentsInChildren<Button>(true);
        if (buttons.Length == 0) return;

        buttons = System.Array.FindAll(buttons, b => b.interactable);
        if (buttons.Length == 0) return;

        GameObject current = EventSystem.current.currentSelectedGameObject;

        // 🟢 If nothing selected, select the first interactable one
        if (current == null || current.GetComponent<Button>() == null)
        {
            EventSystem.current.SetSelectedGameObject(buttons[0].gameObject);
            return;
        }

        int currentIndex = System.Array.IndexOf(buttons, current.GetComponent<Button>());
        if (currentIndex == -1) currentIndex = 0;

        int nextIndex = Mathf.Clamp(currentIndex + direction, 0, buttons.Length - 1);
        EventSystem.current.SetSelectedGameObject(buttons[nextIndex].gameObject);
    }

    public void RestartRace()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            SceneManager.LoadScene("MainMenu");
    }

    public void QuitApplication()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
