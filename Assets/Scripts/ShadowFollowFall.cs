using UnityEngine;


public class ShadowFollowFall : MonoBehaviour
{
    [Header("Growth")]
    public Vector3 smallScale;
    public Vector3 fullScale;


    [Header("Tracking")]
    public Transform snowball;
    public float spawnY;
    public float groundY;


    public void Init(Transform snowballTransform, float spawnYValue, float groundYValue)
    {
        snowball = snowballTransform;
        spawnY = spawnYValue;
        groundY = groundYValue;
    }


    void Update()
    {
        if (snowball == null) return;


        // As the snowball falls from spawnY -> groundY, shadow grows from small -> full
        float y = snowball.position.y;
        float u = Mathf.InverseLerp(spawnY, groundY, y); // 0 at spawnY, 1 at groundY
        u = Mathf.Clamp01(u);


        // Smooth it a little
        float eased = u * u * (3f - 2f * u);
        transform.localScale = Vector3.Lerp(smallScale, fullScale, eased);
    }
}