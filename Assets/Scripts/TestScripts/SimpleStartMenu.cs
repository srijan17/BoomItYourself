using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SimpleStartMenu : MonoBehaviour
{
    // Existing scene references remain available to the developer overlay.
    public GameObject RetryButton;
    public GameObject StartButton;
    public GameObject Panel;

    private WorkbenchHud hud;
    private WorkbenchReferences references;
    private LevelLoader loader;
    private BeginTimer begin;
    private WireManager wiring;
    private CameraMover cameraMover;
    private bool showingResult;
    private Coroutine pendingWin;
    private FirstAssignmentTraining training;
    private bool movingCamera;
    private readonly List<GameObject> developerControls = new();

    private void Start()
    {
        loader = GetComponent<LevelLoader>();
        begin = FindFirstObjectByType<BeginTimer>();
        wiring = GetComponent<WireManager>();
        cameraMover = FindFirstObjectByType<CameraMover>();
        Panel.SetActive(false);
        hud = Instantiate(Resources.Load<WorkbenchHud>("WorkbenchHUD"));
        references = hud.GetComponent<WorkbenchReferences>();
        references.Initialize(loader.mapDrawer, reading =>
        {
            SetWorkbenchBlocked(reading);
            training?.SetReading(reading);
        });
        hud.CreateLevelPicker(loader.levels.Count, OpenPicker, ClosePicker, SelectLevel);
        hud.run.onClick.AddListener(Run);
        hud.reset.onClick.AddListener(Retry);
        hud.retry.onClick.AddListener(Retry);
        hud.next.onClick.AddListener(Advance);
        loader.simulationManager.onNewEvent.AddListener(OnSimulationEvent);

        foreach (var button in FindObjectsByType<Button>(FindObjectsSortMode.None))
        {
            var action = button.onClick;
            if (action.GetPersistentEventCount() == 0)
                continue;

            var target = action.GetPersistentTarget(0);
            if (target != loader && target != begin && !(target is AssistantTest))
                continue;

            developerControls.Add(button.gameObject);
            button.gameObject.SetActive(false);
            if (target == loader && action.GetPersistentMethodName(0) == nameof(LevelLoader.LoadLevel))
                button.onClick.AddListener(RefreshLevel);
        }

        if (loader.currentLevelIndex >= 0)
        {
            RefreshLevel();
            return;
        }

        var director = FindFirstObjectByType<TutorialDirector>();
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

    private void Update()
    {
        if (hud.PickingLevel)
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                ClosePicker();
            return;
        }

        if ((Application.isEditor || Debug.isDebugBuild) && loader.currentLevelIndex >= 0 &&
            !showingResult && !references.panel.activeSelf &&
            Keyboard.current != null && Keyboard.current.f8Key.wasPressedThisFrame)
        {
            foreach (var control in developerControls)
                control.SetActive(!control.activeSelf);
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
        SetWorkbenchBlocked(true);
        training?.SetReading(true);
        hud.SetPickerVisible(true, loader.currentLevelIndex);
    }

    private void ClosePicker()
    {
        hud.SetPickerVisible(false, loader.currentLevelIndex);
        SetWorkbenchBlocked(false);
        training?.SetReading(false);
    }

    private void SelectLevel(int index)
    {
        ClosePicker();
        if (index != loader.currentLevelIndex)
            LoadOrder(index);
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
