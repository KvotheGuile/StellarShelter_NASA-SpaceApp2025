using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ComponentPicker : MonoBehaviour
{
    private static GameObject currentPick = null;
    [SerializeField] Image icon;
    [SerializeField] GameObject objectPrefab;
    [SerializeField] TextMeshProUGUI textBox;

    public static void CheckCurrentPick()
    {
        ComponentScript componenent = currentPick.GetComponent<ComponentScript>();

        if (componenent.HasBeenBuilt()) currentPick = null;
    }

    private void Start()
    {
        // if (objectPrefab != null) Format(objectPrefab);
    }

    public void Format(GameObject _objectPrefab)
    {
        objectPrefab = _objectPrefab;

        textBox.text = _objectPrefab.GetComponent<ComponentScript>().GetName();
        
        Image prefabIcon = objectPrefab.GetComponentInChildren<Image>();
        if (prefabIcon != null)
        {
            icon.sprite = prefabIcon.sprite;
            return;
        }

        SpriteRenderer rendererOfPrefab = objectPrefab.GetComponentInChildren<SpriteRenderer>();
        if (rendererOfPrefab == null) return;
        if (rendererOfPrefab.sprite == null) return;
        icon.sprite = rendererOfPrefab.sprite;
    }

    public void OnClick()
    {
        Debug.Log($"PICKER -> ON CLICK {Random.Range(100, 1000)}");
        if (currentPick != null) Destroy(currentPick);

        currentPick = Instantiate(objectPrefab);
    }
}
