using UnityEngine;


public class SnowballDestroyShadow : MonoBehaviour
{
    public GameObject shadowToDestroy;
    public LayerMask groundMask;
    bool done;


    void Awake()
    {
        if (groundMask.value == 0)
            groundMask = ~0;
    }


    void OnCollisionEnter(Collision collision)
    {
        if (done) return;


        if (((1 << collision.gameObject.layer) & groundMask) == 0) return;


        done = true;
        if (shadowToDestroy != null)
            Destroy(shadowToDestroy);
    }
}