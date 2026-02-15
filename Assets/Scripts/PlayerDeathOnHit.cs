using UnityEngine;

public class PlayerDeathOnHit : MonoBehaviour
{
    void Start()
    {
        if (CacticeGameManager.Instance != null)
            CacticeGameManager.Instance.RegisterPlayer(transform);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Hazard"))
        {
            if (CacticeGameManager.Instance != null)
                CacticeGameManager.Instance.GameOver();
        }
    }

    // If your player uses a CharacterController, collision might come through here instead:
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Hazard"))
        {
            if (CacticeGameManager.Instance != null)
                CacticeGameManager.Instance.GameOver();
        }
    }
}
