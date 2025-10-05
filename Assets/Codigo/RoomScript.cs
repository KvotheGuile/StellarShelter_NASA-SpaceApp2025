using UnityEngine;

public class RoomScript : MonoBehaviour
{

    private void Start()
    {
        BuildingManager.instance.AddRoom(this);
    }

    private void OnDestroy()
    {
        BuildingManager.instance.RemoveRoom(this);
    }

}
