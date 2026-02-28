using UnityEngine;

public class HelixRotation : MonoBehaviour
{
    [Header("Rotation")]
    public float rotationSpeed = 300f;
    public float smoothness = 8f;

    float currentRotationVelocity;

    void Update()
    {
        float input = 0f;

       
        if (Input.GetMouseButton(0))
        {
            input += Input.GetAxis("Mouse X");
        }

 
        if (Input.GetKey(KeyCode.A)) input -= 1f;
        if (Input.GetKey(KeyCode.D)) input += 1f;

    
        if (Input.GetKey(KeyCode.LeftArrow)) input -= 1f;
        if (Input.GetKey(KeyCode.RightArrow)) input += 1f;

      
        float targetVelocity = -input * rotationSpeed;

    
        currentRotationVelocity = Mathf.Lerp(
            currentRotationVelocity,
            targetVelocity,
            smoothness * Time.deltaTime
        );

       
        transform.Rotate(Vector3.up, currentRotationVelocity * Time.deltaTime);
    }
}