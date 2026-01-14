using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using System.IO;

public class PlaneManager : MonoBehaviour
{
    [Header("Camera Settings")]
    public Transform cameraTransform;
    public float smoothTime = 0.3f;
    private Vector3 targetPos;
    private Vector3 velocity = Vector3.zero;
    private int currentIndex = 0;
    

    [Header("Shop Inventory")]
    public ShopItem[] shopInventory;

    [Header("Economy & UI")]
    public int currentMoney = 0;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI lockedText;
    public TextMeshProUGUI priceText;
    public GameObject buyButton;
    public GameObject selectButton;

    [Header("Rotation Settings")]
    public float rotationSpeed = 150f;
    public float returnSpeed = 200f;
    public float threshold = 0.95f;

    private Quaternion[] originalRotations;
    private string saveFilePath;

    void Start()
    {
        saveFilePath = Application.persistentDataPath + "/shopFile.json";
        currentMoney = PlayerPrefs.GetInt("money");
        Debug.Log("SAVE FILE LOCATED AT: " + Application.persistentDataPath);
        if (cameraTransform == null) cameraTransform = Camera.main.transform;

        // Initialize Rotations and Target Position
        if (shopInventory.Length > 0)
        {
            originalRotations = new Quaternion[shopInventory.Length];
            for (int i = 0; i < shopInventory.Length; i++)
            {
                if (shopInventory[i].modelPrefab != null)
                {
                    originalRotations[i] = shopInventory[i].modelPrefab.transform.rotation;
                }
            }
            
            // Set initial camera position to the first item
            UpdateCameraTarget();
            cameraTransform.position = new Vector3(targetPos.x, targetPos.y, targetPos.z - 1);
        }
        LoadGame();
        SetInt("plane", 1); //Defaults to the first plane
        UpdateMoneyUI();
    }

    void Update()
    {
        // if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        // {
        //     SceneManager.LoadScene("MainMenu");
        // }

        cameraTransform.position = Vector3.SmoothDamp(cameraTransform.position, targetPos, ref velocity, smoothTime);

        for (int i = 0; i < shopInventory.Length; i++)
        {
            Transform plane = shopInventory[i].modelPrefab.transform;
            if (plane == null) continue;

            Vector3 dirToPlane = (plane.position - cameraTransform.position).normalized;
            float dot = Vector3.Dot(cameraTransform.forward, dirToPlane);

            if (dot > threshold)
            {
                // Rotate the focused plane
                plane.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.World);
            }
            else if (Quaternion.Angle(plane.rotation, originalRotations[i]) > 0.1f)
            {
                // Return others to original rotation
                plane.rotation = Quaternion.RotateTowards(plane.rotation, originalRotations[i], returnSpeed * Time.deltaTime);
            }
        }
    }

    public void Move(string direction)
    {
        if (direction == "Left" && currentIndex > 0) currentIndex--;
        if (direction == "Right" && currentIndex < shopInventory.Length - 1) currentIndex++;

        UpdateCameraTarget();
    }

    private void UpdateCameraTarget()
    {
        ShopItem currentItem;
        if (shopInventory.Length > 0 && (currentItem = shopInventory[currentIndex]).modelPrefab != null)
        {
            float targetX = currentItem.modelPrefab.transform.position.x;
            targetPos = new Vector3(targetX, cameraTransform.position.y, cameraTransform.position.y);
            if(currentItem.isUnlocked) 
            {
                buyButton.SetActive(false);
                if(PlayerPrefs.GetInt("plane") == currentIndex + 1)
                    selectButton.SetActive(false);
                else
                    selectButton.SetActive(true);
                priceText.text = "";
                lockedText.text = "";
            }
            else
            {
                string colorTag = (currentMoney >= currentItem.price) ? "<color=green>" : "<color=red>";
                selectButton.SetActive(false);
                buyButton.SetActive(true);
                priceText.text = "\nPrice: " + colorTag + currentItem.price + "</color>";
                lockedText.text = "Locked";
                priceText.color = Color.white;
            }
        }
    }

    public void BuyCurrentPlane()
    {
        ShopItem current = shopInventory[currentIndex];

        if (!current.isUnlocked && currentMoney >= current.price)
        {
            currentMoney -= current.price;
            PlayerPrefs.SetInt("money",currentMoney);
            current.isUnlocked = true;
            buyButton.SetActive(false);
            UpdateMoneyUI();
            priceText.text = "";
            lockedText.text = "";
            selectButton.SetActive(true);
            SaveGame();
            Debug.Log("Purchased: " + current.airplaneName);
        }
        else
        {
            Debug.Log(current.isUnlocked ? "Already Owned" : "Not enough money!");
        }
    }
    public ShopItem GetCurrentPlane()
    {
        return shopInventory[currentIndex];
    }

    public void UpdateMoneyUI()
    {
        if (moneyText != null) moneyText.text = "" + currentMoney;
    }

    public void SaveGame()
    {
        SaveData data = new SaveData();
       // data.money = currentMoney;
        data.unlockedPlanes = new bool[shopInventory.Length];

        for (int i = 0; i < shopInventory.Length; i++)
        {
            data.unlockedPlanes[i] = shopInventory[i].isUnlocked;
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);
    }

    public void SelectPlane()
    {
        ShopItem currentPlane = GetCurrentPlane();
        if(currentPlane.isUnlocked)
        {
            selectButton.SetActive(false);
            SetInt("plane", currentIndex + 1);
            // PlayerPrefs.SetInt("plane", currentIndex + 1);
        }
    }

    public void SetInt(string KeyName, int Value)
    {
        PlayerPrefs.SetInt(KeyName, Value); // value 1, 2 sau 3
    }

    public void LoadGame()
    {
        if (File.Exists(saveFilePath))
        {
            string json = File.ReadAllText(saveFilePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            int gold = PlayerPrefs.GetInt("plane");
           // currentMoney = data.money + gold;
            for (int i = 0; i < data.unlockedPlanes.Length; i++)
            {
                if (i < shopInventory.Length)
                    shopInventory[i].isUnlocked = data.unlockedPlanes[i];
            }
            UpdateMoneyUI();
        }
    }
}

[System.Serializable]
public class ShopItem
{
    public string airplaneName;
    public int price;
    public GameObject modelPrefab; // Assign the Airplane Object already in the scene here
    public bool isUnlocked;
}

[System.Serializable]
public class SaveData
{
 //   public int money;
    public bool[] unlockedPlanes;
}