using System.Collections.Generic;
using UnityEngine;

public class ComponentScript : MonoBehaviour
{
    Color originalColor;
    [SerializeField] SpriteRenderer renderer;
    [SerializeField] Collider2D collider;
    [SerializeField] bool built;
    [SerializeField] string nameComponent;

    [SerializeField] List<GameObject> collisions;

    private void Start()
    {
        originalColor = renderer.color;
        BlockManager.Instance?.AddComp(this);
        collisions = new List<GameObject>();


        built = false;
        collider.isTrigger = true;
        renderer.sortingOrder = 10;

        if (gameObject.tag == "Room")
        {
            renderer.sortingOrder = 4;
        }
    }

    private void OnDestroy()
    {
        BlockManager.Instance?.RemoveComp(this);
    }

    private void Update()
    {
        UpdateColor();
        FollowMouse();
        FlipUpdate();
        UpdateBuild();
    }

    void FlipUpdate()
    {
        if (built) return;

        if (Input.GetKeyUp(KeyCode.F))
        {
            Flip();
        }
    }

    void Flip()
    {
        float angle = transform.localEulerAngles.z;
        angle += 90f;
        transform.eulerAngles = new Vector3(0, 0, angle);
    }

    void UpdateBuild()
    {
        if (built) return;

        if (Input.GetMouseButtonDown(0))
        {
            Build();
        }
    }

    void UpdateColor()
    {
        if (built)
        {
            renderer.color = originalColor;
            return;
        }

        bool valid = ValidPosition();
        Color newColor = originalColor;

        if (valid)
        {
            newColor.r *= 0.25f;
            newColor.b *= 0.25f;
        }
        else
        {
            newColor.g *= 0.25f;
            newColor.b *= 0.25f;
        }

        renderer.color = newColor;
    }

    void FollowMouse()
    {
        if (built) return;
        Vector2 targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        float gridSize = 5f;

        targetPosition.x = Mathf.RoundToInt(targetPosition.x * gridSize) * 1f / gridSize;
        targetPosition.y = Mathf.RoundToInt(targetPosition.y * gridSize) * 1f / gridSize;

        transform.position = targetPosition;
    }

    bool ValidPosition()
    {
        if (Input.mousePosition.y < 190) return false;
        if (BlockManager.Instance == null) return true;

        if (gameObject.tag == "Room") return collisions.Count <= 0;

        if (collisions.Count > 1) return false;
        if (collisions.Count < 1) return false;

        return collisions[0].tag == "Room";
    }

    bool Build()
    {
        if (!ValidPosition()) return false;

        built = true;
        collider.isTrigger = false;
        renderer.sortingOrder = 6;

        if (gameObject.tag == "Room")
        {
            renderer.sortingOrder = 3;
        }

        Rigidbody2D rigidbody2D = gameObject.AddComponent<Rigidbody2D>();
        rigidbody2D.bodyType = RigidbodyType2D.Kinematic;

        ComponentPicker.CheckCurrentPick();

        return true;
    }


    public bool HasBeenBuilt()
    {
        return built;
    }

    public string GetName()
    {
        return nameComponent;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collisions.Contains(collision.gameObject)) return;
        collisions.Add(collision.gameObject);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collisions.Contains(collision.gameObject)) return;
        collisions.Remove(collision.gameObject);
    }
}
