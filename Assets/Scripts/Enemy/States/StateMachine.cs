using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// Handles logic for switching enemy states
/// 
/// This is a generic StateMachine.
/// All unique enemy statemachines should be a child of this class.
/// </summary>
public class StateMachine
{
    //From: https://learn.unity.com/tutorial/develop-a-modular-flexible-codebase-with-the-state-programming-pattern
    //And: https://gameprogrammingpatterns.com/state.html 

    /// <summary>
    /// The current state of the state machine
    /// </summary>
    public State CurrentState { get; private set; }

    //instances of each possible state
    public IdleState _idleState;
    public ChaseState _chaseState;
    public MeleeAttackState _meleeAttackState;
    public ShootState _shootState;
    public DeadState _deadState;
    public CooldownState _cooldownState;
    public DocileState _docileState;

    private Enemy Owner;

    public StateMachine(Enemy owner)
    { 
        Owner = owner;

        SetUpStates(Owner);
    }

    /// <summary>
    /// Initialization/Set up states:
    /// Each state are loaded via protected virtual methods for the sake of modularity when scripting new and unique behaviors
    /// Assuming that each state has no new functions, everything you need to execute code or behavior is provided by the base class.
    /// </summary>
    /// <param name="owner">The current Enemy entity using this instance</param>
    protected virtual void SetUpStates(Enemy owner)
    {
        _meleeAttackState = MeleeAttackState(owner);
        _shootState = ShootState(owner);
        _cooldownState = CooldownState(owner);
        _chaseState = ChaseState(owner);
        _idleState = IdleState(owner);
        _deadState = DeadState(owner);
        _docileState = DocileState(owner);
    }

    // States, they may not look like it but they're there to assign enemy specific states
    // without the programmer having to copy paste or rewrite the whole roster of states.
    // Any enemy that utilizes a modified state script must have their own statemachine script.
    // To load an enemy specific state for your enemy, override your state of choice
    // with a new one that is a child of that specific state.
    // A fair bit of writing but definitely better than re-initializing all the other states
    // for one unique state.
    // Custom Statemachines that are a child of this one must be initialized in their respective
    // enemy script.
    protected virtual MeleeAttackState MeleeAttackState(Enemy owner)
    {
        return new MeleeAttackState(owner);
    }
    protected virtual ShootState ShootState(Enemy owner)
    {
        return new ShootState(owner);
    }

    protected virtual CooldownState CooldownState(Enemy owner)
    {
        return new CooldownState(owner);
    }

    protected virtual ChaseState ChaseState(Enemy owner)
    {
        return new ChaseState(owner);
    }

    protected virtual IdleState IdleState(Enemy owner)
    {
        return new IdleState(owner);
    }

    protected virtual DeadState DeadState(Enemy owner)
    {
        return new DeadState(owner);
    }

    protected virtual DocileState DocileState(Enemy owner)
    {
        return new DocileState(owner);
    }

    /// <summary>
    /// Set the starting state. ONLY pass THIS state machine's state fields as parameters
    /// </summary>
    /// <param name="state"></param>
    public void Initialize(State state)
    {
        CurrentState = state;
        state.Enter();
    }

    /// <summary>
    /// Exit current state and enter another. ONLY pass THIS state machine's state fields as parameters
    /// </summary>
    /// <param name="nextState"></param>
    public void TransitionTo(State nextState)
    {
        CurrentState.Exit();
        CurrentState = nextState;
        nextState.Enter();
    }

    /// <summary>
    /// Allows state machine to update the current state
    /// </summary>
    public void Update()
    {
        if (CurrentState != null)
        {
            //Debug.Log("updating state machine");
            CurrentState.Update();
        }
    }

}
