using UnityEngine;

public class CameraMove : MapObjectSingleton<CameraMove>
{
    private Vector3 offset = new Vector3(0, 3, -3);
    private Transform target => PlayerController.Instance.transform;

    private const float sensitivity = 3f;

    private float yaw = 0f;
    private float pitch = 0f;
    private const float minPitch = -60f;
    private const float maxPitch = 30f;

    Vector3 desiredPosition;

    public override void RestartStage()
    {
        yaw = 0;
        pitch = 0;
    }

    void LateUpdate()
    {
        Move();
    }

    private void Move()
    {
        float mouseX = GameManager.canMove ? Input.GetAxis("Mouse X") * sensitivity : 0;
        float mouseY = GameManager.canMove ? Input.GetAxis("Mouse Y") * sensitivity : 0;

        yaw += mouseX;
        pitch -= mouseY;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        desiredPosition = target.position + Quaternion.Euler(pitch, yaw, 0) * offset;

        Ray ray = new Ray(target.position, desiredPosition - target.position);
        Debug.DrawLine(target.position, desiredPosition, Color.red);
        RaycastHit hitInfo;
        float rayCastLength = (target.position - desiredPosition).magnitude;
        int layerMask = ~LayerMask.GetMask("SmallObject", "Ignore Raycast");
        bool hasRayHit = Physics.Raycast(ray, out hitInfo, rayCastLength, layerMask);
        if (hasRayHit) desiredPosition = hitInfo.point;
        float offsetAmount = hasRayHit ? hitInfo.distance / rayCastLength : 1.0f;

        transform.position = desiredPosition;
        transform.LookAt(target.position + (Vector3.up * (1.5f * offsetAmount)));
    }
}