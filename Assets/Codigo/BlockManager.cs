using System.Collections.Generic;
using UnityEngine;

public class BlockManager : MonoBehaviour
{
    public static BlockManager Instance;
    List<ComponentScript> allBlocks;
    //[SerializeField] List<GameObject> TEMPORAL_BLOCK_PREFABS;

    private void Awake()
    {
        Instance = this;
        allBlocks = new List<ComponentScript>();
    }

    private void Update()
    {
        //Debug.Log($"MOUSE POS: {Input.mousePosition}");
        //Debug.Log($"COMPONENT AMOUNT: {allBlocks.Count}");
        /*
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(TEMPORAL_BLOCK_PREFABS[Random.Range(0, TEMPORAL_BLOCK_PREFABS.Count)], transform);
        }//*/
    }


    public void AddComp(ComponentScript comp)
    {
        if (allBlocks.Contains(comp)) return;
        allBlocks.Add(comp);
    }

    public void RemoveComp(ComponentScript comp)
    {
        if (!allBlocks.Contains(comp)) return;
        allBlocks.Remove(comp);
    }

}
