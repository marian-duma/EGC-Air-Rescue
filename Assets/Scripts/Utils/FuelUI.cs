using System;
using Plane;
using UnityEngine;

public class FuelUI : MonoBehaviour
{
    private const float EMPTY = 135f;
    private FuelSystem _system;
    [SerializeField] private RectTransform _transform; 
    private void Start()
    {
        _system = SceneSingleton.GetSingleton().GetFuelSystem();
    }

    void Update()
    {
        if (_system == null || !_system.isActiveAndEnabled)
    {
        var singleton = SceneSingleton.GetSingleton();
        if (singleton != null) 
        {
            _system = singleton.GetFuelSystem();
        }
        return; // Skip this frame until we have the new system
    }
        float i = _system.GetNormalisedFuel() * EMPTY;
        float z = EMPTY - i;
        //_transform.Rotate();
        _transform.rotation = Quaternion.Euler(_transform.rotation.x,_transform.rotation.y,z);
        //_transform.rotation.eulerAngles = new Vector3
        //Debug.Log($"Fuel percentage: {_system.GetNormalisedFuel()*100f},z = {z} ");
    }
}
