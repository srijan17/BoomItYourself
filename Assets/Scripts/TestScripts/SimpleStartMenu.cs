using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SimpleStartMenu : MonoBehaviour
{
    // Existing scene references remain available to the developer overlay.
    public GameObject RetryButton;
    public GameObject StartButton;
    public GameObject Panel;

    [SerializeField] private WorkbenchHud hud;
    [SerializeField] private Transform screen;
    private WorkbenchReferences references;
    private LevelLoader loader;
    private BeginTimer begin;
    private WireManager wiring;
    private CameraMover cameraMover;
    private bool showingResult;
    private TutorialDirector director;
    private bool transitioning;
    private Coroutine pendingWin;
    private FirstAssignmentTraining training;
    private bool movingCamera;
    private bool workbenchBlocked;
    [SerializeField] private RoomSession room;

    public bool RoomPaused => paused;
    public bool CanLeaveTable => loader && loader.currentLevelIndex >= 0 &&
        !loader.simulationManager.isSimulationRunning && !workbenchBlocked &&
        !transitioning && !hud.PickingLevel && !hud.options.gameObject.activeSelf &&
        (training == null || training.IsComplete);

    public void RefreshRoomInput() => ApplyWorkbenchInput();
    [SerializeField] private Button[] developerControls;

    private void Start()
    {
        loader = GetComponent<LevelLoader>();
        begin = FindFirstObjectByType<BeginTimer>();
        wiring = GetComponent<WireManager>();
        cameraMover = FindFirstObjectByType<CameraMover>();
        Panel.SetActive(false);
        hud.overlay.SetActive(false);
        references = hud.GetComponent<WorkbenchReferences>();
        references.Initialize(loader.mapDrawer, reading =>
        {
            SetWorkbenchBlocked(reading);
            training?.SetReading(reading);
        });
        hud.menu.onClick.AddListener(TogglePause);
        hud.resume.onClick.AddListener(TogglePause);
        hud.settings.onClick.AddListener(hud.options.Open);
        hud.quit.onClick.AddListener(hud.options.Quit);
        hud.BindLevelPicker(loader.levels.Count, OpenPicker, ClosePicker, SelectLevel);
        hud.run.onClick.AddListener(Run);
        hud.reset.onClick.AddListener(Retry);
        hud.retry.onClick.AddListener(() => LeaveResult(true));
        hud.next.onClick.AddListener(() => LeaveResult(false));
        loader.simulationManager.onNewEvent.AddListener(OnSimulationEvent);

        foreach (var button in developerControls)
        {
            button.gameObject.SetActive(false);
            var action = button.onClick;
            if (action.GetPersistentEventCount() > 0 && action.GetPersistentTarget(0) == loader &&
                action.GetPersistentMethodName(0) == nameof(LevelLoader.LoadLevel))
                button.onClick.AddListener(RefreshLevel);
        }

        director = FindFirstObjectByType<TutorialDirector>();
        if (loader.currentLevelIndex >= 0)
        {
            RefreshLevel();
            return;
        }

        if (director != null)
            training = director.BeginOrientation(hud, loader, wiring, begin, EnterWorkshop);
        if (training != null)
            SetWorkbenchBlocked(true);
        else
            Advance();
    }

    private void EnterWorkshop()
    {
        SetWorkbenchBlocked(false);
        Advance();
    }

    private float previousSpeed;
    private bool paused;

    private void TogglePause()
    {
        if (showingResult || loader.currentLevelIndex < 0) return;
        if (!paused) previousSpeed = Time.timeScale;
        paused = !paused;
        Time.timeScale = paused ? 0 : previousSpeed;
        hud.pause.SetActive(paused);
        SetWorkbenchBlocked(paused);
        training?.SetReading(paused);
    }

    private void OnDisable()
    {
        if (paused) Time.timeScale = previousSpeed;
    }

    private void Update()
    {
        hud.clock.SetText("{0:2} s", loader.simulationManager.simulationElapsedTime);
        if (hud.options.gameObject.activeSelf) return;
        bool escape = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        if (escape && room != null && room.CloseInspection()) return;
        if (references.panel.activeSelf)
        {
            if (escape) references.Close();
            return;
        }
        if (hud.PickingLevel)
        {
            if (escape) ClosePicker();
            return;
        }
        if (escape) TogglePause();
        if (paused || (room != null && room.IsAway)) return;

        if ((Application.isEditor || Debug.isDebugBuild) && loader.currentLevelIndex >= 0 &&
            !showingResult && !references.panel.activeSelf &&
            Keyboard.current != null && Keyboard.current.f8Key.wasPressedThisFrame)
        {
            foreach (var control in developerControls)
                control.gameObject.SetActive(!control.gameObject.activeSelf);
        }
    }

    private void Run()
    {
        if (!showingResult && !loader.simulationManager.isSimulationRunning)
            begin.StartTimer();
    }

    private void OnSimulationEvent(SimulationEvent evt)
    {
        if (evt.EventType == SimulationEventType.StartSimulation)
        {
            hud.SetRunning();
            training?.SimulationStarted();
        }
    }

    private void Retry()
    {
        loader.simulationManager.ResetSimulation();
        loader.ResetAndLoadHero();
        RefreshLevel();
    }

    private void OpenPicker()
    {
        if (room != null && room.IsAway) return;
        hud.pause.SetActive(false);
        hud.SetPickerVisible(true, loader.currentLevelIndex);
    }

    private void ClosePicker()
    {
        hud.SetPickerVisible(false, loader.currentLevelIndex);
        hud.pause.SetActive(paused);
    }

    private void SelectLevel(int index)
    {
        ClosePicker();
        if (paused) TogglePause();
        if (index != loader.currentLevelIndex)
            LoadOrder(index);
    }

    private async void LeaveResult(bool retry)
    {
        if (!showingResult || transitioning)
            return;

        transitioning = true;
        try
        {
            if (director && director.isActiveAndEnabled)
                await director.PlayStoryAsync(loader.levels[loader.currentLevelIndex], retry, hud);
        }
        catch (System.Exception exception)
        {
            Debug.LogException(exception, this);
        }
        finally
        {
            transitioning = false;
        }

        if (!this || !isActiveAndEnabled || !showingResult)
            return;

        if (retry) Retry();
        else Advance();
    }

    private void Advance()
    {
        LoadOrder((loader.currentLevelIndex + 1) % loader.levels.Count);
    }

    private void LoadOrder(int index)
    {
        loader.simulationManager.ResetSimulation();
        loader.LoadLevelAt(index);
        RefreshLevel();
    }

    private void RefreshLevel()
    {
        references.Close();
        HideMenu();
        hud.ShowLevel(loader.currentLevelIndex + 1, loader.levels.Count);
        training?.LevelReady();
    }

    public void ShowMenu(bool win)
    {
        if (showingResult)
            return;

        references.Close();
        showingResult = true;
        SetWorkbenchBlocked(true);
        if (win)
        {
            pendingWin = StartCoroutine(RevealWin());
            return;
        }

        ShowCard(false);
    }

    private System.Collections.IEnumerator RevealWin()
    {
        var hero = loader.heroParent.GetComponentInChildren<HeroTarget>();
        if (movingCamera && hero)
            cameraMover.FrameVictory(hero.transform.position);

        float start = Time.unscaledTime;
        while (Time.unscaledTime - start < HeroTarget.TumbleDuration)
        {
            if (movingCamera)
                cameraMover.UpdateVictory(Time.unscaledTime - start);
            yield return null;
        }

        if (movingCamera)
            cameraMover.EndVictory();
        pendingWin = null;
        ShowCard(true);
    }

    private void ShowCard(bool win)
    {
        hud.ShowResult(win, loader.currentLevelIndex == loader.levels.Count - 1);
        training?.ShowResult(win);
    }

    private void SetWorkbenchBlocked(bool blocked)
    {
        if (blocked && !workbenchBlocked)
            movingCamera = cameraMover != null && cameraMover.enabled;
        workbenchBlocked = blocked;
        ApplyWorkbenchInput();
    }

    private void ApplyWorkbenchInput()
    {
        bool seated = room == null || !room.IsAway;
        bool available = seated && !workbenchBlocked;
        hud.station.interactable = hud.station.blocksRaycasts = available;
        hud.toolbar.SetActive(available);
        references.tabs.SetActive(available);
        wiring.enabled = available;
        if (cameraMover)
            cameraMover.enabled = available && (cameraMover.enabled || movingCamera || room != null);
    }

    public void HideMenu()
    {
        if (!showingResult)
            return;

        if (pendingWin != null)
        {
            StopCoroutine(pendingWin);
            if (movingCamera)
                cameraMover.EndVictory();
            pendingWin = null;
        }
        showingResult = false;
        hud.overlay.SetActive(false);
        SetWorkbenchBlocked(false);
    }
}
