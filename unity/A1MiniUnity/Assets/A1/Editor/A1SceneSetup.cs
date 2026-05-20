using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class A1SceneSetup
{
    private const string ScenePath = "Assets/A1/Scenes/A1MinimalScene.unity";

    [MenuItem("A1/Setup Minimal Scene")]
    public static void Run()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "A1Bridge";
        cube.transform.position = Vector3.zero;
        cube.transform.localScale = new Vector3(1.4f, 1.4f, 1.4f);
        cube.AddComponent<A1Bridge>();

        var text = new GameObject("A1Text");
        text.transform.position = new Vector3(0f, 1.65f, 0f);
        text.transform.rotation = Quaternion.Euler(15f, 0f, 0f);
        var textMesh = text.AddComponent<TextMesh>();
        textMesh.text = "A1 Unity Ready";
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.characterSize = 0.18f;
        textMesh.fontSize = 48;
        textMesh.color = Color.white;

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 1.25f, -5.2f);
        cameraObject.transform.rotation = Quaternion.Euler(12f, 0f, 0f);
        var camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.08f, 0.09f, 0.11f);

        var lightObject = new GameObject("Directional Light");
        lightObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
        var light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;

        PlayerSettings.companyName = "A1Spike";
        PlayerSettings.productName = "FlutterUnityEmbedA1";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.example.flutter_unity_embed_a1.unity");
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel22;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = true;

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };

        Debug.Log("A1 minimal scene configured at " + ScenePath);
    }
}
