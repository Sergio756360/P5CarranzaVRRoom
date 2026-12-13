using UnityEngine;

public class AnimateReticle : MonoBehaviour
{
    [Header("Spin Settings")]
    [Tooltip("Speed of rotation in degrees per second.")]
    public float rotationSpeed = 90f;

    [Header("Pulse (Scale) Settings")]
    [Tooltip("How fast the reticle pulses in and out.")]
    public float pulseSpeed = 3f;
    [Tooltip("How much larger/smaller the reticle gets.")]
    public float pulseAmount = 0.2f;

    private Vector3 initialScale;

    void Start()
    {
        // Save the starting size of the reticle
        initialScale = transform.localScale;
    }

    void Update()
    {
        
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);

       
        float scaleOffset = Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = initialScale + (Vector3.one * scaleOffset);
    }
}


