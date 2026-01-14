namespace Plane
{
    using UnityEngine;

    public class PlaneStateController : MonoBehaviour
    {
        public PlaneState State { get; private set; } = PlaneState.Grounded;

        [SerializeField] private AccelerationController _movement;

        public void StartTakeoff()
        {
            if (State != PlaneState.Grounded) return;
            State = PlaneState.TakingOff;
            _movement.EnableEngines();
        }

        public void FinishTakeoff()
        {
            if (State != PlaneState.TakingOff) return;
            State = PlaneState.Flying;
        }

        public void StartLanding()
        {
            if (State != PlaneState.Flying) return;
            State = PlaneState.Landing;
           // _movement.ReduceSpeed();
        }

        public void FinishLanding()
        {
            State = PlaneState.Grounded;
            _movement.DisableEngines();
        }

        public void Crash()
        {
            State = PlaneState.Crashed;
            _movement.DisableEngines();
        }
    }
}