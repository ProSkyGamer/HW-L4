#region

using System;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Infrastracture.GameInput
{
    public interface IInputManager : IDisposable
    {
        public void Enable();
        public void Disable();

        public bool IsEnabled { get; }

        public Vector3 MovementInput { get; }

        public Vector3 MousePosition { get; }
        public Vector3 MouseDelta { get; }

        public bool IsFiringKeyPressed { get; }
        public bool IsRotationKeyPressed { get; }
    }
}