using System.Collections.Generic;
using UnityEngine;

public class HotBar : MonoBehaviour
{
    [SerializeField] Transform holder;
    [SerializeField] GameObject pickerPrefab;
    [SerializeField] List<GameObject> componentPrefabs;
    [SerializeField] List<GameObject> roomPrefabs;

    public int lastGamephase = -1;
    public bool change = false;

    private void Update()
    {
        if (lastGamephase != (int)BuildingManager.instance.GetGamePhase())
        {
            lastGamephase = (int)BuildingManager.instance.GetGamePhase();
            change = true;
        }


        if (!change) return;
        change = false;
        UpdateBar();
    }

    public void UpdateBar()
    {
        if (pickerPrefab == null) return;
        if (BuildingManager.instance == null) return;


        int childCount = holder.childCount;
        for (int i = childCount - 1; i >= 0; i--)
        {
            Destroy(holder.GetChild(i).gameObject);
        }


        List<GameObject> prefabList = null;
        if (BuildingManager.instance.GetGamePhase() == GamePhase.rooms)
        {
            prefabList = roomPrefabs;
        }
        else if (BuildingManager.instance.GetGamePhase() == GamePhase.interiors)
        {
            prefabList = componentPrefabs;
        }

        if (prefabList == null) return;
        if (prefabList.Count == 0) return;

        foreach (GameObject prefab in prefabList)
        {
            GameObject newPicker = Instantiate(pickerPrefab, holder);
            ComponentPicker pickerScript = newPicker.GetComponent<ComponentPicker>();
            pickerScript.Format(prefab);
        }

    }

}
