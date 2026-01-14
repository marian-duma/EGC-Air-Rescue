using System;
using System.Runtime.CompilerServices;
using Plane;
using TMPro;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSingleton : MonoBehaviour
{
   private static GameObject _planeSelected;
   private static SceneSingleton _sceneSingleton;
   private string sceneId = "Shop";
   [SerializeField] private TextMeshProUGUI reward;
   [SerializeField] private GameObject winPanel;
   [SerializeField] private GameObject playPanel;
   [SerializeField] private GameObject losePanel;
   
   public MovementController GetMovementController()
   {
      return playPanel.GetComponent<MovementController>();
   }

   public FuelSystem GetFuelSystem()
   {
      return _planeSelected.GetComponent<FuelSystem>();
   }

   private void Awake()
   {
      _sceneSingleton = this;
      init(); // Ensure the plane is selected as soon as the scene starts
}

   public void Lose()
   {
      losePanel.SetActive(true);
      playPanel.SetActive(false);
   }
   public void Win(int count)
   {
      playPanel.SetActive(false);
      winPanel.SetActive(true);
      reward.text = $"{count}";
      int money = PlayerPrefs.GetInt("money");
      money += count;
      PlayerPrefs.SetInt("money",money);
   }
   
   public static SceneSingleton GetSingleton()
   {
      if (_sceneSingleton == null)
    {
        _sceneSingleton = FindAnyObjectByType<SceneSingleton>();
        if(_sceneSingleton != null) _sceneSingleton.init();
    }
    return _sceneSingleton;
   }
   [SerializeField] private  GameObject _plane1;
   [SerializeField] private  GameObject _plane2;
   [SerializeField] private  GameObject _plane3;
   public GameObject GetPlane()
   {
      return _planeSelected;
   }
   
   
   public void init()
   {
      _sceneSingleton = this;
      switch (PlayerPrefs.GetInt("plane"))
      {
         case 1:
            _planeSelected = _plane1;
            break;
         case 2:
            _planeSelected = _plane2;
            break;
         case 3 :
            _planeSelected = _plane3;
            break;
         default:
            Debug.LogError("Error getting plane from scene, putting default");
            _planeSelected = _plane1;
            break;
      }
      _planeSelected.SetActive(true);
   }

   public void ReturnToLobby()
   {
      SceneManager.LoadScene(sceneId);
   }
   
}
