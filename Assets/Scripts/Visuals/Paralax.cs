using UnityEngine;

public class Paralax : MonoBehaviour
{
    public Transform cam;
    public Vector2 paralaxStrength;

    Vector2 camAnchor, transformAnchor;

    void Start()
    {
        camAnchor = cam.position;
        transformAnchor = transform.position;
    }

    void Update()
    {
        Vector2 offset = (Vector2)cam.position - camAnchor;

        transform.position = transformAnchor - offset * paralaxStrength;
    }
}
