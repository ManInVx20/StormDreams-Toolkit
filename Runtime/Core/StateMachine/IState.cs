namespace StormDreams.Toolkit.Core
{
    /// <summary>A single state of a <see cref="StateMachine"/>.</summary>
    public interface IState
    {
        /// <summary>Called once when the machine switches to this state.</summary>
        void OnEnter();

        /// <summary>Called every <see cref="StateMachine.Tick"/> while this state is current.</summary>
        void OnUpdate(float deltaTime);

        /// <summary>Called every <see cref="StateMachine.FixedTick"/> while this state is current.</summary>
        void OnFixedUpdate(float fixedDeltaTime);

        /// <summary>Called once when the machine switches away from this state.</summary>
        void OnExit();
    }
}
