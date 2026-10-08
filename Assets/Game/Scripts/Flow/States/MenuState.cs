using Game.Core.States;
using UnityEngine;

namespace Game.Flow.States
{
    // Title and Cleared use separate instances of this class.
    // Each instance remembers which screen to show.
    public class MenuState : IState
    {
        private readonly GameObject screen;

        public MenuState(GameObject screen)
        {
            this.screen = screen;
        }

        public virtual void Enter() => screen.SetActive(true);
        public virtual void Update(float deltaTime) { }
        public virtual void Exit() => screen.SetActive(false);
    }
}
