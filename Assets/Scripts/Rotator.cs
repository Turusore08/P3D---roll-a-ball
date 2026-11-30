using UnityEngine;

/// <summary>
/// Continuously rotates a PickUp collectible around all three axes.
/// </summary>
public class Rotator : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(new Vector3(15f, 30f, 45f) * Time.deltaTime);
    }
}
