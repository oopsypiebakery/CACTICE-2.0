using UnityEngine;

public class CactusWobble : MonoBehaviour
{
    [Header("References")]
    public PlayerMovement playerMovement;
    public Transform visualRoot; 

    [Header("Arms")]
    public Transform leftArm;
    public Transform rightArm;
    public float armSwingSpeed = 12f;
    public float armSwingAmount = 30f;
    [Range(0, 90)] public float armRestAngle = 70f; // How much they tilt DOWN naturally

    [Header("Wobble (Tilt)")]
    public float wobbleSpeed = 10f;
    public float wobbleAmount = 8f;

    [Header("Squash & Stretch (Bounce)")]
    public float bounceSpeed = 12f;
    public float bounceAmount = 0.1f;

    [Header("Smoothing")]
    public float transitionSpeed = 5f;

    private Rigidbody playerRb;
    private float currentWobbleTimer;
    private float currentBounceTimer;
    private float speedIntensity;
    private Vector3 originalScale;

    void Start()
    {
        if (playerMovement != null)
            playerRb = playerMovement.GetComponent<Rigidbody>();
        
        if (visualRoot == null)
            visualRoot = transform;

        originalScale = visualRoot.localScale;
    }

    void Update()
    {
        if (playerRb == null || visualRoot == null) return;

        float currentSpeed = new Vector3(playerRb.linearVelocity.x, 0, playerRb.linearVelocity.z).magnitude;
        float targetIntensity = Mathf.Clamp01(currentSpeed / playerMovement.moveSpeed);
        speedIntensity = Mathf.Lerp(speedIntensity, targetIntensity, Time.deltaTime * transitionSpeed);

        // Calculate the base "Downward" rotation
        // If your arms are T-posed on the Z axis, we tilt them on Z to bring them down
        Quaternion leftRest = Quaternion.Euler(0, 0, armRestAngle);
        Quaternion rightRest = Quaternion.Euler(0, 0, -armRestAngle);

        if (speedIntensity > 0.01f)
        {
            currentWobbleTimer += Time.deltaTime * wobbleSpeed;
            currentBounceTimer += Time.deltaTime * bounceSpeed;

            // 1. Body Wobble
            float tilt = Mathf.Sin(currentWobbleTimer) * wobbleAmount * speedIntensity;
            visualRoot.localRotation = Quaternion.Euler(0, 0, tilt);

            // 2. Body Bounce
            float bounce = Mathf.Sin(currentBounceTimer) * bounceAmount * speedIntensity;
            visualRoot.localScale = new Vector3(
                originalScale.x - (bounce * 0.5f),
                originalScale.y + bounce,
                originalScale.z - (bounce * 0.5f)
            );

            // 3. Arm Swing with Offset
            float swing = Mathf.Sin(currentWobbleTimer) * armSwingAmount * speedIntensity;
            
            if (leftArm != null) 
                leftArm.localRotation = leftRest * Quaternion.Euler(swing, 0, 0);
            if (rightArm != null) 
                rightArm.localRotation = rightRest * Quaternion.Euler(-swing, 0, 0);
        }
        else
        {
            // Reset to the angled "Rest" position, not the T-Pose
            visualRoot.localRotation = Quaternion.Slerp(visualRoot.localRotation, Quaternion.identity, Time.deltaTime * transitionSpeed);
            visualRoot.localScale = Vector3.Lerp(visualRoot.localScale, originalScale, Time.deltaTime * transitionSpeed);
            
            if (leftArm != null) 
                leftArm.localRotation = Quaternion.Slerp(leftArm.localRotation, leftRest, Time.deltaTime * transitionSpeed);
            if (rightArm != null) 
                rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, rightRest, Time.deltaTime * transitionSpeed);
        }
    }
}