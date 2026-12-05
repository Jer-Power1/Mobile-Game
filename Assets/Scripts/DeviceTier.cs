using UnityEngine;
using UnityEngine.Rendering.Universal;

public static class DeviceTier
{
    private const string TierKey = "ArcaneSurvivor_Tier";
    private const string ModeKey = "ArcaneSurvivor_HighFPS";
    private static readonly string[] Names = { "Low", "Mid", "High" };
    private static UniversalRenderPipelineAsset activePipeline;
    private static UniversalRenderPipelineAsset sourcePipeline;
    private static int appliedTier = -1;
    public static int Override => Mathf.Clamp(PlayerPrefs.GetInt(TierKey, 0), 0, 3);
    public static bool HighFPS => PlayerPrefs.GetInt(ModeKey, 0) == 1;
    public static string CurrentName => appliedTier < 0 ? "Default" : Names[appliedTier];
    public static string OverrideName => Override == 0 ? "Auto" : Names[Override - 1];

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void OnBoot()
    {
        if (Application.platform == RuntimePlatform.Android)
            Apply();
    }

    public static void NextTier()
    {
        PlayerPrefs.SetInt(TierKey, (Override + 1) % 4);
        PlayerPrefs.Save();
        Apply();
    }

    public static void ToggleFrameRate()
    {
        PlayerPrefs.SetInt(ModeKey, HighFPS ? 0 : 1);
        PlayerPrefs.Save();
        Apply();
    }

    private static void Apply()
    {
        int memory = SystemInfo.systemMemorySize;
        int automatic = memory >= 7000 ? 2 : memory >= 3500 ? 1 : 0;
        int tier = Override == 0 ? automatic : Override - 1;
        int index = System.Array.IndexOf(QualitySettings.names, Names[tier]);
        if (index < 0) return;

        if (appliedTier != tier || activePipeline == null)
        {
            if (activePipeline != null) QualitySettings.renderPipeline = sourcePipeline;
            QualitySettings.SetQualityLevel(index, true);
            var original = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
            if (original == null) return;
            var previous = activePipeline;
            sourcePipeline = original;
            activePipeline = Object.Instantiate(original);
            QualitySettings.renderPipeline = activePipeline;
            if (previous != null) Object.Destroy(previous);
            appliedTier = tier;
        }
        float scale = tier == 0 ? .75f : tier == 1 ? .9f : 1f;
        activePipeline.renderScale = HighFPS ? Mathf.Min(scale, .8f) : scale;
        Application.targetFrameRate = HighFPS && tier > 0 ? 60 : 30;
        Telemetry.Log("perf_mode", $"tier={CurrentName} target={Application.targetFrameRate} scale={activePipeline.renderScale:F2}");
    }
}
