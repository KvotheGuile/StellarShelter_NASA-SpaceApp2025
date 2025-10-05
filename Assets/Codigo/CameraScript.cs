using UnityEngine;

public class CameraScript : MonoBehaviour
{

    Camera cam;
    Vector3 currentPosition;
    float currentSize;
    float lerpSpeed = 0.4f;

    private void Awake()
    {
        cam = Camera.main;
        InvokeRepeating("UpdateSize", 1, 0.2f);

    }

    private void Update()
    {
        UpdatePosition();
    }

    void UpdatePosition()
    {
        //Debug.Log($"Current Position {currentPosition}");
        transform.position = currentPosition;

        Vector3 targetPosition = CameraTargetPosition();

        currentPosition = new Vector3
            (
                Mathf.Lerp(currentPosition.x, targetPosition.x, lerpSpeed),
                Mathf.Lerp(currentPosition.y, targetPosition.y, lerpSpeed),
                -10
            );
    }

    void UpdateSize()
    {
        //cam.orthographicSize = currentSize;
        //cam.orthographicSize = currentSize;

        if (currentSize != CameraTargetSize())
        {
            currentSize = CameraTargetSize();
            cam.orthographicSize = currentSize;
        }
    }

    Vector3 CameraTargetPosition()
    {
        if (GetCurrentGamePhase() == GamePhase.interiors && BuildingManager.instance != null)
        {
            if (BuildingManager.instance.GetSelectedRoom() != null)
            {
                Vector3 target = BuildingManager.instance.GetSelectedRoom().transform.position;
                target.z = -10;
                target.y -= 0.5f;
                return target;
            }
        }

        if (GetCurrentGamePhase() == GamePhase.finishedBuilding)
        {
            return new Vector3(0, 1, -10f);
        }

        return new Vector3(0, 0, -10);
    }

    float CameraTargetSize()
    {
        if (GetCurrentGamePhase() == GamePhase.interiors)
        {
            return 3f;
        }

        if (GetCurrentGamePhase() == GamePhase.rooms)
        {
            return 7f;
        }

        if (GetCurrentGamePhase() == GamePhase.finishedBuilding)
        {
            return 7.5f;
        }

        return 5f;
    }

    GamePhase GetCurrentGamePhase()
    {
        if (BuildingManager.instance == null) return GamePhase.rooms;

        return BuildingManager.instance.GetGamePhase();
    }
}
