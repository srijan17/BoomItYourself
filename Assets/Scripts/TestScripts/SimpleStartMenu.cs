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
    private LevelLoader loader;
    private BeginTimer begin;
    private WireManager wiring;
    private CameraMover cameraMover;
    private bool showingResult;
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

        if (loader.currentLevelIndex < 0)
            Advance();
        else
            RefreshLevel();
    }

    private void Update()
    {
        if ((Application.isEditor || Debug.isDebugBuild) && !showingResult &&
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
            hud.run.interactable = false;
            hud.runLabel.text = "RUNNING";
        }
    }

    private void Retry()
    {
        loader.simulationManager.ResetSimulation();
        loader.ResetAndLoadHero();
        RefreshLevel();
    }

    private void Advance()
    {
        loader.simulationManager.ResetSimulation();
        if (loader.currentLevelIndex == loader.levels.Count - 1)
            loader.currentLevelIndex = -1;

        loader.LoadLevel(null);
        RefreshLevel();
    }

    private void RefreshLevel()
    {
        HideMenu();
        hud.ShowLevel(loader.currentLevelIndex + 1, loader.levels.Count);
    }

    public void ShowMenu(bool win)
    {
        if (showingResult)
            return;

        showingResult = true;
        wiring.enabled = false;
        movingCamera = cameraMover != null && cameraMover.enabled;
        if (movingCamera)
            cameraMover.enabled = false;

        hud.ShowResult(win, loader.currentLevelIndex == loader.levels.Count - 1);
    }

    public void HideMenu()
    {
        if (!showingResult)
            return;

        showingResult = false;
        hud.overlay.SetActive(false);
        wiring.enabled = true;
        if (movingCamera)
            cameraMover.enabled = true;
    }
}
