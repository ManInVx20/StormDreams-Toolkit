namespace StormDreams.Toolkit.Core
{
    /// <summary>Convenience base for states that only need some of the <see cref="IState"/> callbacks.</summary>
    public abstract class BaseState : IState
    {
        public virtual void OnEnter()
        {
        }

        public virtual void OnUpdate(float deltaTime)
        {
        }

        public virtual void OnFixedUpdate(float fixedDeltaTime)
        {
        }

        public virtual void OnExit()
        {
        }
    }
}
