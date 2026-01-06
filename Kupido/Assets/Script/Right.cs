using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Right : MonoBehaviour
{
    public float minX = -13.5f;
    public float maxX = 23f;
    public float minY = -2.7f;
    public float maxY = 2.2f;

    void Update()
    {
        // Optional: Handle any updates here if necessary.
    }

    private void OnMouseOver()
    {
        // Move the camera right
        Camera.main.transform.position += Vector3.right * 15f * Time.deltaTime;

        // Clamp the camera's position, but allow Y to move freely while limiting X
        Camera.main.transform.position = ClampCameraPosition(Camera.main.transform.position);
    }

    private Vector3 ClampCameraPosition(Vector3 position)
    {
        return new Vector3(
            Mathf.Clamp(position.x, minX, maxX), // Clamp X between min and max
            Mathf.Clamp(position.y, minY, maxY), // Clamp Y between min and max
            position.z // Keep Z unchanged
        );
    }
}
