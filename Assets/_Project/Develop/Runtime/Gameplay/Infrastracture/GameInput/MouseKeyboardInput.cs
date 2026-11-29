#region

using System.Collections;
using Runtime.Utilities.CoroutinesManagement;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Infrastracture.GameInput
{
    public class MouseKeyboardInput : IInputManager
    {
        private const string VerticalAxisName = "Vertical";
        private const string HorizontalAxisName = "Horizontal";

        private readonly ICoroutinesPerformer _coroutinesPerformer;

        private Vector3 _previousMousePosition;
        private Coroutine _mousePositionCoroutine;

        public bool IsEnabled { get; private set; }

        public Vector3 MovementInput => IsEnabled == false
            ? Vector3.zero
            : new Vector3(Input.GetAxisRaw(HorizontalAxisName), 0f, Input.GetAxisRaw(VerticalAxisName));

        public Vector3 MousePosition => IsEnabled == false ? Vector3.zero : Input.mousePosition;
        public Vector3 MouseDelta => IsEnabled == false ? Vector3.zero : MousePosition - _previousMousePosition;
        public bool IsFiringKeyPressed => IsEnabled != false && Input.GetKeyDown(KeyCode.Mouse0);
        public bool IsRotationKeyPressed => IsEnabled != false && Input.GetKey(KeyCode.Mouse1);

        public MouseKeyboardInput(ICoroutinesPerformer coroutinesPerformer)
        {
            _coroutinesPerformer = coroutinesPerformer;
        }

        public void Enable()
        {
            if (IsEnabled)
                return;

            IsEnabled = true;

            if (_mousePositionCoroutine == null)
                _mousePositionCoroutine = _coroutinesPerformer.StartPerform(UpdateMousePosition());
        }

        private IEnumerator UpdateMousePosition()
        {
            while (true)
            {
                yield return new WaitForEndOfFrame();

                _previousMousePosition = MousePosition;
            }
        }

        public void Disable()
        {
            if (IsEnabled == false)
                return;

            IsEnabled = false;

            if (_mousePositionCoroutine != null)
            {
                _coroutinesPerformer.StopPerform(_mousePositionCoroutine);
                _mousePositionCoroutine = null;
            }
        }

        public void Dispose()
        {
            if (_mousePositionCoroutine != null)
            {
                _coroutinesPerformer?.StopPerform(_mousePositionCoroutine);
                _mousePositionCoroutine = null;
            }
        }
    }
}