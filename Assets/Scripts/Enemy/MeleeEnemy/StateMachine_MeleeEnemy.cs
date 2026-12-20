using UnityEditor;
using UnityEngine;

public class StateMachine_MeleeEnemy : StateMachine
{
    public StateMachine_MeleeEnemy(Enemy owner) : base(owner)
    {
    }

    protected override DeadState DeadState(Enemy owner)
    {
        return new DeadState_MeleeEnemy(owner);
    }
}
