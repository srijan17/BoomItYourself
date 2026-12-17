using UnityEngine;

public class HeroTarget : ITarget
{
    public const float TumbleDuration = 1.65f;
    public bool isDead = false;
    private bool hasEscaped;

    public HeroRunner2 heroRunner; // Reference to the HeroRunner script

    private void Start()
    {
        targetType = TargetType.Hero;
        heroRunner = GetComponent<HeroRunner2>(); // Get the HeroRunner component attached to the same GameObject
        if (heroRunner == null)
        {
            Debug.LogError("HeroRunner component not found on the GameObject.");
        }
       // Initialize the target name or any other necessary properties
        targetName = "HeroTarget"; // Example target name
        SimulationManager.Instance.onNewEvent.AddListener(NewEvent);
    }


    public override void NewEvent(SimulationEvent simEvent)
    {
        if ( simEvent.EventType == SimulationEventType.StartSimulation)
        {
            // heroRunner is the reference to the HeroRunner script, you can call its methods or access its properties here
            if(heroRunner!=null){
                hasEscaped = false;
                heroRunner.StartJourney(); // Show the hero runner object
            }
        }
     
    }

    public override void ResetTarget()
    {
        StopAllCoroutines();
        isDead = false;
        hasEscaped = false;
        if(heroRunner!=null){
            heroRunner.Reset(); // Hide the hero runner object
        }
        // Implement the behavior to reset the target
    }

    public void KillHero()
    {
        if (isDead || hasEscaped || heroRunner == null)
            return;

        isDead = true;
        heroRunner.isRunning = false;
        heroRunner.nextJunction = null;
        StartCoroutine(Tumble());
        var simulation = SimulationManager.Instance;
        simulation.AddSimulationEvent(heroRunner.gameObject.name, SimulationEventType.HeroDied, simulation.simulationElapsedTime);
    }

    private System.Collections.IEnumerator Tumble()
    {
        var feed = CameraMover.DungeonFeed;
        Vector3 launch = transform.position;
        Quaternion facing = transform.rotation;
        Vector3 direction = CameraMover.LaunchDirection(feed, launch);
        Vector3 forward = feed ? feed.transform.forward : Vector3.forward;
        Vector3 velocity = direction * 7 + Vector3.up * 13 - forward * 4;
        Vector3 pivot = Vector3.up * .9f;
        Vector3 axis = Vector3.Cross(Vector3.up, direction);
        for (float t = 0; t < TumbleDuration; t += Time.unscaledDeltaTime)
        {
            Vector3 travel = velocity * t - Vector3.up * (12 * t * t);
            Quaternion spin = Quaternion.AngleAxis(610 * t, axis);
            transform.SetPositionAndRotation(launch + travel + pivot - spin * pivot, spin * facing);
            yield return null;
        }
    }

    public void Escape()
    {
        if (isDead || hasEscaped || heroRunner == null)
            return;

        hasEscaped = true;
        var simulation = SimulationManager.Instance;
        simulation.AddSimulationEvent(heroRunner.gameObject.name, SimulationEventType.HeroEscaped, simulation.simulationElapsedTime);
    }
}
