using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public class CameraMovementControl : MonoBehaviour
{
    public PatternMatcher reference;
    public Camera cam;

    List<Transform> components = new List<Transform>();

    private void Update()
    {
        Vector2 playerPos = reference.player.body.position;
        Vector2 patternPos = reference.pattern.body.position;

        Vector2 furthestPos = patternPos;
        float furthestDistance = Vector2.Distance(playerPos, patternPos);

        foreach(Transform component in components)
        {
            float distance = Vector2.Distance(playerPos, component.position);

            if (distance > furthestDistance)
            {
                Debug.Log("YEah " + component.name);
                furthestDistance = distance;
                furthestPos = component.position;
            }
        }

        float scale = furthestDistance / 2f;
        scale = Mathf.Clamp(scale, 5, 20);

        Vector2 totalPosition = playerPos + furthestPos;

        Vector2 averagePosition = totalPosition / 2;
        Vector3 targetPosition = averagePosition;

        targetPosition.y += 1;
        targetPosition.z = transform.position.z;

        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime/1.2f);

        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, scale, Time.deltaTime);
    }

    public void AddComponent(Transform transform) => components.Add(transform);
}
