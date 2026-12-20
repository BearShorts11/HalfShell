using UnityEngine;

// Generic Cooldown State that does nothing for enemies that do not have such state
internal class CooldownState_None : CooldownState
{
    public CooldownState_None(Enemy owner) : base(owner)
    {
    }

    public override void Update()
    {
        // Do nothing
    }
}

