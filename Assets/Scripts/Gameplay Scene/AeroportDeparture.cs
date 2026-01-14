using System;
using System.Collections;
using System.Collections.Generic;
using Plane;
using Unity.VisualScripting;
using UnityEngine;
using Random = Unity.Mathematics.Random;

namespace Gameplay_Scene
{
    public class AeroportDeparture : MonoBehaviour
    {
        [SerializeField] private TakeoffLandingCoroutineController _controller;
        private PassengerSystem _passengers;
        //cum incarcam oameni?
        [Header("Prefabs")]
        public GameObject obj1Prefab;
        public GameObject obj2Prefab;

        [Header("Spawn Settings")]
        private Transform spawnPoint;           
        public Transform target;               
        private int numberOfObjects = 10;       
        public float spawnRadius = 5f;         
        public Vector2 objectSizeOffset = new Vector2(1f, 1f); 
        public float minDistanceBetweenObjects = 1.5f; 

        [Header("Movement Settings")]
        public float moveDuration = 2f;        
        public float staggerDelay = 0.2f;      
        public AnimationCurve moveCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f); 
        public AnimationCurve scaleCurve;      

        private List<GameObject> spawnedObjects = new List<GameObject>();

        private void Start()
        {
            var singleton = SceneSingleton.GetSingleton();
            if (singleton == null) return; 

            var plane = singleton.GetPlane();
            if (plane == null) return;

            _passengers = plane.GetComponent<PassengerSystem>();
            spawnPoint = transform;
            numberOfObjects = _passengers.Capacity;
            GenerateObjects();
            StartMovingObjects();
            _passengers.LoadPassengers();
            //_controller.StartTakeoff();
            
        }
        
        public void GenerateObjects()
        {
            spawnedObjects.Clear();

            List<Vector3> usedPositions = new List<Vector3>();

            for (int i = 0; i < numberOfObjects; i++)
            {
                GameObject prefab = UnityEngine.Random.value > 0.5f ? obj1Prefab : obj2Prefab;
                if (prefab == null) continue;

                Vector3 spawnPos = GetValidSpawnPosition(usedPositions);
                usedPositions.Add(spawnPos);

                GameObject obj = Instantiate(prefab, spawnPos,Quaternion.identity);
                obj.transform.localScale = Vector3.one; 
                spawnedObjects.Add(obj);
            }
        }
        
        public void StartMovingObjects()
    {
        StartCoroutine(MoveObjectsWithStagger());
    }

    private Vector3 GetValidSpawnPosition(List<Vector3> usedPositions)
    {
        int attempts = 0;
        const int maxAttempts = 50;

        while (attempts < maxAttempts)
        {
            // Random position in XZ circle around spawnPoint
            Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * spawnRadius;
            Vector3 candidate = spawnPoint.position + new Vector3(randomCircle.x, 0f, randomCircle.y);

            bool valid = true;
            foreach (Vector3 used in usedPositions)
            {
                if (Vector3.Distance(candidate, used) < minDistanceBetweenObjects)
                {
                    valid = false;
                    break;
                }
            }

            if (valid) return candidate;
            attempts++;
        }

        // Fallback: just return a random position if too many overlaps
        Vector2 fallback =UnityEngine.Random.insideUnitCircle * spawnRadius;
        return spawnPoint.position + new Vector3(fallback.x, 0f, fallback.y);
    }

    private IEnumerator MoveObjectsWithStagger()
    {
        for (int i = 0; i < spawnedObjects.Count; i++)
        {
            GameObject obj = spawnedObjects[i];
            if (obj != null)
            {
                StartCoroutine(MoveAndBubble(obj.transform));
            }

            yield return new WaitForSeconds(staggerDelay);
        }

        yield return new WaitForSeconds(2);
        StartTakeoff();
    }

    private void StartTakeoff()
    {
        foreach (var v in spawnedObjects)
        {
            Destroy(v);
        }
        _controller.StartTakeoff();
    }

    private IEnumerator MoveAndBubble(Transform objTransform)
    {
        Vector3 startPos = objTransform.position;
        Vector3 endPos = target.position;

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveDuration;

            // Curved position lerp
            float curveT = moveCurve.Evaluate(t);
            objTransform.position = Vector3.Lerp(startPos, endPos, curveT);

            // Bubble scale effect
            float scaleFactor = scaleCurve.Evaluate(t);
          //  Debug.Log($"scale = {scaleFactor}");
            objTransform.localScale = Vector3.one * scaleFactor;
            yield return null;
        }

        // Ensure final position and scale
        objTransform.position = endPos;
       // objTransform.localScale = Vector3.one;
    }
        
        
        
    }
}