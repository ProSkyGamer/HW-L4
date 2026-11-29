#region

using System;

#endregion

namespace Runtime.Gameplay.Features.AI
{
    public interface IBrain : IDisposable
    {
        public void Enable();

        public void Update(float deltaTime);

        public void Disable();
    }
}