using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class CameraSetupEditor
{
    [MenuItem("Tools/Setup CameraController on Main Camera")]
    public static void SetupCameraController()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            #if UNITY_2023_1_OR_NEWER
            cam = Object.FindFirstObjectByType<Camera>();
            #else
            cam = Object.FindAnyObjectByType<Camera>();
            #endif
            if (cam == null)
            {
                Debug.LogError("No Camera found in scene. Add a Camera first.");
                return;
            }
        }

        GameObject camGO = cam.gameObject;

        // Ensure tag
        if (camGO.tag != "MainCamera")
        {
            camGO.tag = "MainCamera";
            Debug.Log("Tagged camera as MainCamera.");
        }

        var cc = camGO.GetComponent<CameraController>();
        if (cc == null)
        {
            cc = camGO.AddComponent<CameraController>();
            Debug.Log("Added CameraController to Main Camera.");
        }

        // Find player by tag or PlayerMovement
        GameObject playerGO = GameObject.FindWithTag("Player");
        if (playerGO == null)
        {
            #if UNITY_2023_1_OR_NEWER
            var pm = Object.FindFirstObjectByType<PlayerMovement>();
            #else
            var pm = Object.FindAnyObjectByType<PlayerMovement>();
            #endif
            if (pm != null) playerGO = pm.gameObject;
        }

        if (playerGO != null)
        {
            cc.player = playerGO.transform;
            Debug.Log($"Assigned player '{playerGO.name}' to CameraController.");
        }
        else
        {
            Debug.LogWarning("Player not found: please tag your player GameObject with 'Player' or add a PlayerMovement component.");
        }

        // Lock cursor when entering play is handled by the script's Awake.

        // Mark scene dirty so change persists
        EditorUtility.SetDirty(cc);
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("CameraController setup complete. Press Play to test.");
    }
}
