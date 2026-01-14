using System;
using Plane;
using TMPro;
using UnityEngine;

public class AccelerationController : MonoBehaviour
{
    private Transform plane;
    [SerializeField] private float _speed = 5f;
    private float _currentSpeed;
    [SerializeField] private PlaneConfig _planeConfig;
    private bool _enginesActive = false;
    private bool flag;
    private bool lose = false;
    [SerializeField] private GameObject explosion;
    public void NoMoreFuel()
    {
        _enginesActive = false;
    }

    public void FuelAppears()
    {
        _enginesActive = true;
    }

    public void DisableEngines()
    {
        _enginesActive = false;
        flag = false;
    }

    public void EnableEngines()
    {
        _enginesActive = true;
        flag = true;
        _currentSpeed = _speed;
    }

    private void Start()
    {
        _currentSpeed = 0;
        plane = transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (!flag)
            return;
        if (lose)
            return;
        
        // Debug.Log($"pos == {plane.position}, forward == {plane.forward}, time = {Time.deltaTime}");
        Vector3 vec = transform.position;
        if (!_enginesActive && !lose)
        {
            vec += -plane.up * Time.deltaTime * _currentSpeed;
            transform.position = vec;
        }
        else if (_enginesActive && _currentSpeed < _speed)
        {
            _currentSpeed += Time.deltaTime * _planeConfig.brakingForce;
            if (_currentSpeed > _speed)
                _currentSpeed = _speed;
        }

        float multiplier = Time.deltaTime * _currentSpeed;
        vec += plane.forward * multiplier;
        transform.position = vec;
    }

    private void OnCollisionEnter(Collision other)
    {
        lose = true;
        explosion.SetActive(true);
       explosion.GetComponent<Animation>().Play();
       SceneSingleton.GetSingleton().Lose();
    }
}
