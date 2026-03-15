// Contributor: Michael Klein

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class GrannyAI : MonoBehaviour
{

    public List<GameObject> Waypoints;

    public float MinIdleTimeSecs = 3f;
    public float MaxIdleTimeSecs = 8f;
    public float Speed = 1f;

    private NavigateToWaypointState navigateToWaypointState;
    private IdleState idleState;
    private DanceState danceState;

    private StateManager _stateManager = new();
    private StateContext _stateContext;

    void Awake()
    {
        if (Waypoints.Count == 0)
            Debug.LogWarning("No waypoints have been assigned to " + name);

        InitializeStates();
        _stateContext = BuildStateContext();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _stateManager.ChangeState(idleState, _stateContext);
    }

    // Update is called once per frame
    void Update()
    {
        _stateManager.Tick(_stateContext);
    }

    private StateContext BuildStateContext()
    {
        StateContext stateContext = new(this.gameObject, ChangeState);
        stateContext.SetData("waypoints", Waypoints);
        stateContext.SetData("minIdleTime", MinIdleTimeSecs);
        stateContext.SetData("maxIdleTime", MaxIdleTimeSecs);
        return stateContext;
    }

    private void ChangeState(string state)
    {

        if (string.Equals(state, "dance", System.StringComparison.OrdinalIgnoreCase))
        {
            _stateManager.ChangeState(danceState, _stateContext);
        }
        else if (string.Equals(state, "patrol", System.StringComparison.OrdinalIgnoreCase))
        {
            _stateManager.ChangeState(navigateToWaypointState, _stateContext);
        }
        else if (string.Equals(state, "idle", System.StringComparison.OrdinalIgnoreCase))
        {
            _stateManager.ChangeState(idleState, _stateContext);
        }
        else
        {
            Debug.LogError(state + " does not have a proper state mapping.");
        }
    }

    private void InitializeStates()
    {
        navigateToWaypointState = new();
        idleState = new();
        danceState = new();
    }
}
