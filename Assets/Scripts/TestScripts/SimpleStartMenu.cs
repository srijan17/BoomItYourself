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
    [SerializeField] private Button[] developerControls;
    [SerializeField] private MachineRecipeView recipeView;
    private MachineRoot boundMachine;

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
        if (paused) return;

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
        if (showingResult || loader.simulationManager.isSimulationRunning)
            return;
        MachineRoot machine = null;
        if (loader.CurrentLevelIsMachine)
        {
            machine = loader.CurrentMachine;
            if (machine == null || !machine.CanRun) return;
            // Establish the attempt before StartSimulation releases the RUN source pulse.
            machine.BeginAttempt();
            hud.SetRunning();
        }
        begin.StartTimer();
        // A machine failure can resolve synchronously inside the StartSimulation dispatch;
        // StartSimulation sets the shared running flag after its listeners return.
        if (machine != null && machine.HasResult && loader.simulationManager.isSimulationRunning)
            loader.simulationManager.isSimulationRunning = false;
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
        var machine = loader.CurrentMachine;
        // BeginTimer still dispatches StartSimulation. Only the machine source should offer a port.
        if (begin != null)
            begin.gameObject.SetActive(machine == null || loader.currLevelData.runSourcePrefab == null);
        BindMachine(machine);
        if (recipeView != null)
        {
            if (machine != null) recipeView.Show(machine);
            else recipeView.Hide();
        }
        hud.ShowLevel(loader.currentLevelIndex + 1, loader.levels.Count);
        training?.LevelReady();
    }

    private void BindMachine(MachineRoot machine)
    {
        if (boundMachine == machine) return;
        if (boundMachine != null) boundMachine.onResultShown.RemoveListener(OnMachineResult);
        boundMachine = machine;
        if (boundMachine != null) boundMachine.onResultShown.AddListener(OnMachineResult);
    }

    private void OnMachineResult()
    {
        if (boundMachine == null) return;
        if (showingResult) return;
        references.Close();
        showingResult = true;
        SetWorkbenchBlocked(true);
        bool win = boundMachine.LastOutcome == MachineOutcome.Success;
        loader.HaltActiveTimers();
        hud.ShowMachineResult(boundMachine, win, loader.currentLevelIndex == loader.levels.Count - 1);
        training?.ShowResult(win);
    }

    private void OnDestroy()
    {
        if (boundMachine != null)
            boundMachine.onResultShown.RemoveListener(OnMachineResult);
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
        hud.station.interactable = hud.station.blocksRaycasts = !blocked;
        hud.toolbar.SetActive(!blocked);
        references.tabs.SetActive(!blocked);
        if (!blocked)
        {
            wiring.enabled = true;
            if (movingCamera)
                cameraMover.enabled = true;
            return;
        }

        wiring.enabled = false;
        movingCamera = cameraMover != null && cameraMover.enabled;
        if (movingCamera)
            cameraMover.enabled = false;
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
