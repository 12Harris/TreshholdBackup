using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.InputSystem.EnhancedTouch;

public class LightingController : MonoBehaviour
{

    [SerializeField]
    private Material _nightSkyBox;
    public Material NightSkyBox => _nightSkyBox;

    [SerializeField]
    private Material _daySkyBox;
    public Material DaySkyBox => _daySkyBox;
    public static LightingController Instance;

    private void Awake()
    {
        Instance = this;
    }

    public static void EnableFog(bool enable = true, float density = 0.1f, bool black = false)
    {
        if (enable)
        {
            UnityEngine.RenderSettings.fog = true;

            if (black)
                UnityEngine.RenderSettings.fogColor = Color.black;
            else
                UnityEngine.RenderSettings.fogColor = new Color(1f,1f,0.55f);
            UnityEngine.RenderSettings.fogMode = FogMode.Linear;
            UnityEngine.RenderSettings.fogDensity = density;
            UnityEngine.RenderSettings.fogStartDistance = 110;
            UnityEngine.RenderSettings.fogEndDistance = 150;
        }
        else
        {
            UnityEngine.RenderSettings.fog = false;
        }
    }

    public static void MakeNightLighting()
    {
        SetSkybox(Instance.NightSkyBox);
        UnityEngine.RenderSettings.ambientIntensity = 0.1f;
        UnityEngine.RenderSettings.reflectionIntensity = 0.05f;
    }

    public static void MakeDayLighting()
    {
        SetSkybox(Instance.DaySkyBox);
        UnityEngine.RenderSettings.ambientIntensity = 1;
        UnityEngine.RenderSettings.reflectionIntensity = 1f;
        EnableFog(false);
    }

    // Set the skybox material
    public static void SetSkybox(Material skyboxMaterial)
    {
        UnityEngine.RenderSettings.skybox = skyboxMaterial;
    }
}