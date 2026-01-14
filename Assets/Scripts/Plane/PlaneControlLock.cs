using System;

namespace Plane
{
    using UnityEngine;

    public class PlaneControlLock : MonoBehaviour
    {
        public bool InputEnabled { get; private set; } = true;
        public bool EnginesEnabled { get; private set; } = true;

         private AccelerationController _acceleration;
         private MovementController _controller;

         private void Start()
         {
             _controller = SceneSingleton.GetSingleton().GetMovementController();
             _acceleration = GetComponent<AccelerationController>();
                LockControl();
         }

         public void LockControl()
        {
            InputEnabled = false;
            EnginesEnabled = false;
            _acceleration.DisableEngines();
            _controller.DisableControls();
        }

        public void UnlockControl()
        {
            InputEnabled = true;
            EnginesEnabled = true;
            _acceleration.EnableEngines();
            _controller.EnableControls();
        }
    }
}