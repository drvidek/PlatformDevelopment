using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

namespace Multi
{
    public class PointerController : MonoBehaviour
    {
        public struct Pointer
        {
            public Pointer(Vector2 screenPosition, bool isPressed, int touchID)
            {
                this.screenPosition = screenPosition;
                this.isPressed = isPressed;
                this.touchID = touchID;
            }

            public Vector2 screenPosition;
            public bool isPressed;
            public int touchID;

            public Vector3 GetWorldPosition(Camera camera, bool useCameraZ = false)
            {
                Vector3 worldPos = camera.ScreenToWorldPoint(screenPosition);
                if (!useCameraZ)
                    worldPos.z = 0;
                return worldPos;
            }

            public bool MatchTouchID(int touchID)
            {
                return this.touchID == touchID;
            }
        }

        /// <summary>
        /// Signals a new pointer every frame during which contact is made with the screen.
        /// </summary>
        public UnityEvent<Pointer> onPointerUpdate;

        public bool isAnyPointerActive
        {
            get => Touch.activeTouches.Count > 0;
        }

        void Start()
        {
            EnhancedTouchSupport.Enable();
        }

        void Update()
        {
            if (isAnyPointerActive)
            {
                foreach (var touch in Touch.activeTouches)
                {
                    onPointerUpdate.Invoke(new Pointer(touch.screenPosition, touch.inProgress, touch.touchId));
                }
            }
        }
    }
}