using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float cameraSpeed;

    // Update is called once per frame
   
    private void FixedUpdate()
    {
        //if (playerTransform == null) return;
        CameraMove();
    }

    void CameraMove()
    {
        Vector3 newPosition = transform.position;
        newPosition.x = Mathf.Lerp(newPosition.x, playerTransform.position.x, cameraSpeed * Time.deltaTime);
        newPosition.y = Mathf.Lerp(newPosition.y, playerTransform.position.y, cameraSpeed * Time.deltaTime);
        transform.position = newPosition;
    }
}
