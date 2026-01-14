using System;
using Plane;
using Unity.VisualScripting;

namespace Gameplay_Scene
{
  using UnityEngine;
using System.Collections;

public class TakeoffLandingCoroutineController : MonoBehaviour
{
     private PlaneControlLock control;
     private Transform plane;

     private void Start()
     {
         control = SceneSingleton.GetSingleton().GetPlane().GetComponent<PlaneControlLock>();
         plane = SceneSingleton.GetSingleton().GetPlane().transform;
     }

     [Header("Landing")]
     [SerializeField] private Transform landingPoint;
    [SerializeField] private float landingMoveSpeed = 15f;
    [SerializeField] private float landingRotateSpeed = 3f;

    [Header("Takeoff")]
    [SerializeField] private Transform takeoffExitPoint;
    [SerializeField] private float takeoffMoveSpeed = 20f;
    [SerializeField] private float takeoffRotateSpeed = 4f;

    private Coroutine _currentRoutine;

    public void StartLanding()
    {
        StopCurrent();
        _currentRoutine = StartCoroutine(LandingRoutine());
    }

    private IEnumerator LandingRoutine()
    {
        control.LockControl();

        // 2. Летим к точке посадки
        yield return MoveAndRotateToPoint(
            landingPoint,
            landingMoveSpeed,
            landingRotateSpeed
        );

        plane.position = landingPoint.position;
        plane.rotation = landingPoint.rotation;

        // тут: выгрузка пассажиров / анимации
    }

    // ================= TAKEOFF =================

    public void StartTakeoff()
    {
        StopCurrent();
        _currentRoutine = StartCoroutine(TakeoffRoutine());
    }

    private IEnumerator TakeoffRoutine()
    {
        // 1. Всё ещё без управления
        control.LockControl();

        // 2. Выруливание / разгон / вылет
        yield return MoveAndRotateToPoint(
            takeoffExitPoint,
            takeoffMoveSpeed,
            takeoffRotateSpeed
        );
        
        // 3. Возвращаем контроль игроку
        control.UnlockControl();
        
    }

    // ================= COMMON =================

    private IEnumerator MoveAndRotateToPoint(
        Transform target,
        float moveSpeed,
        float rotateSpeed
    )
    {
        float t = 0f;
        while (Vector3.Distance(plane.position, target.position) > 0.1f)
        {
            // движение
            plane.position = Vector3.MoveTowards(
                plane.position,
                target.position,
                moveSpeed * Time.deltaTime
            );

            // поворот
            Quaternion targetRot = Quaternion.LookRotation(
                (target.position - plane.position).normalized,
                Vector3.up
            );
            t += Time.deltaTime/10;
            plane.rotation = Quaternion.Slerp(
                plane.rotation,
                target.rotation,
                t
            );

            yield return null;
        }
    }

    private void StopCurrent()
    {
        if (_currentRoutine != null)
            StopCoroutine(_currentRoutine);
    }
}
}