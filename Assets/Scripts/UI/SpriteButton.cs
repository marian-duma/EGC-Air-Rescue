using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
public class SpriteButton : MonoBehaviour, IPointerDownHandler
{
    public PlaneManager manager; 
    
    public string direction; 
    public void OnPointerDown(PointerEventData eventData)
    {
        if(manager == null) return;
        if(direction.Equals("Left") || direction.Equals("Right"))
        {
            manager.Move(direction);
        }
        else if(direction.Equals("MainMenu"))
        {
            manager.SaveGame();
            SceneManager.LoadScene(direction);
        }
        else if(direction.Equals("Buy"))
        {
            if(!manager.GetCurrentPlane().isUnlocked) 
                manager.BuyCurrentPlane();
        }
        else return;
    }
}