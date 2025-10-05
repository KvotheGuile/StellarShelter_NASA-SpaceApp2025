using System.Collections.Generic;
using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    public static BuildingManager instance;
    List<RoomScript> rooms;
    RoomScript selectedRoom;
    int selectedRoomIndex;
    [SerializeField] GamePhase gamePhase;

    private void Awake()
    {
        instance = this;
        rooms = new List<RoomScript>();
    }

    private void Start()
    {
        gamePhase = GamePhase.rooms;
    }

    public void ChangeRoom(int change)
    {
        selectedRoomIndex += change;
        if (selectedRoomIndex < 0) selectedRoomIndex += rooms.Count;
    }

    public void NextPhase()
    {

        if (gamePhase == GamePhase.interiors) 
        {
            gamePhase = GamePhase.finishedBuilding;
            return;
        }
        gamePhase = GamePhase.interiors;
    }

    public void AddRoom(RoomScript newRoom)
    {
        Debug.Log($"NEW ROOM is null? {selectedRoom == null}, COUNT {rooms.Count}");
        if (rooms.Contains(newRoom)) return;
        rooms.Add(newRoom);

        selectedRoomIndex = 0;
        Debug.Log($"NEW ROOM is null? {selectedRoom == null}, COUNT {rooms.Count}");
    }

    public void RemoveRoom(RoomScript oldRoom)
    {
        if (!rooms.Contains(oldRoom)) return;

        rooms.Remove(oldRoom);

        /*
        if (oldRoom == selectedRoom || selectedRoom == null)
        {
            if (rooms.Count > 0) selectedRoom = rooms[rooms.Count - 1];
        }//*/
    }

    public RoomScript GetSelectedRoom()
    {
        if (rooms.Count < 1) return null;
        if (rooms.Count == 1) return rooms[0];
        return rooms[selectedRoomIndex % rooms.Count];
    }

    public GamePhase GetGamePhase()
    {
        return gamePhase;
    }
}


public enum GamePhase
{
    rooms,
    interiors,
    finishedBuilding
}
