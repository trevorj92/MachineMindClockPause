using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace MachineMindClockPause;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public sealed class ClockPausePlugin : BaseUnityPlugin
{
    private const string PluginGuid = "trevorj92.machinemind.clockpause";
    private const string PluginName = "Machine Mind Clock Pause";
    private const string PluginVersion = "1.0.0";

    private ConfigEntry<KeyboardShortcut> _toggleKey = null!;
    private DayNightManager? _dayNightManager;
    private Harmony? _harmony;
    private GUIStyle? _pauseIndicatorStyle;
    private GUIStyle? _pauseIndicatorShadowStyle;
    private bool _paused;

    private void Awake()
    {
        _toggleKey = Config.Bind(
            "Clock",
            "ToggleKey",
            new KeyboardShortcut(KeyCode.F8),
            "Key to pause or resume the in-game day clock.");

        _harmony = new Harmony(PluginGuid);
        _harmony.PatchAll();
        Logger.LogInfo($"{PluginName} loaded. Toggle the day clock with {_toggleKey.Value}.");
    }

    private void Update()
    {
        if (_toggleKey.Value.IsDown())
        {
            _paused = !_paused;
            DayLoopPausePatch.SetUserPaused(_dayNightManager, _paused);
            Logger.LogInfo($"Day clock {(_paused ? "paused" : "resumed")}.");
        }

        if (_dayNightManager == null)
        {
            _dayNightManager = UnityEngine.Object.FindAnyObjectByType<DayNightManager>();
            if (_dayNightManager != null)
            {
                DayLoopPausePatch.Attach(_dayNightManager);
                DayLoopPausePatch.SetUserPaused(_dayNightManager, _paused);
            }
        }
    }

    private void OnDestroy()
    {
        DayLoopPausePatch.SetUserPaused(_dayNightManager, paused: false);
        _harmony?.UnpatchSelf();
    }

    private void OnGUI()
    {
        if (!DayLoopPausePatch.IsPaused)
        {
            return;
        }

        if (_pauseIndicatorStyle == null)
        {
            _pauseIndicatorStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 22,
                fontStyle = FontStyle.Bold
            };
        }
        _pauseIndicatorStyle.normal.textColor = Color.white;

        _pauseIndicatorShadowStyle ??= new GUIStyle(_pauseIndicatorStyle);
        _pauseIndicatorShadowStyle.normal.textColor = Color.black;

        const float width = 280f;
        const float height = 40f;
        var indicator = new Rect((Screen.width - width) / 2f, Screen.height - height - 24f, width, height);
        GUI.Label(new Rect(indicator.x + 2f, indicator.y + 2f, width, height), "Time Paused", _pauseIndicatorShadowStyle);
        GUI.Label(indicator, "Time Paused", _pauseIndicatorStyle);
    }

}

[HarmonyPatch(typeof(DayNightManager), nameof(DayNightManager.SetStopDayLoop))]
internal static class DayLoopPausePatch
{
    private static DayNightManager? _manager;
    private static bool _gamePaused;
    private static bool _userPaused;
    private static bool _applyingModState;

    internal static bool IsPaused => _gamePaused || _userPaused;

    internal static void Attach(DayNightManager manager)
    {
        if (_manager != manager)
        {
            _manager = manager;
            _gamePaused = false;
        }
    }

    internal static void SetUserPaused(DayNightManager? manager, bool paused)
    {
        _userPaused = paused;
        if (manager != null)
        {
            Attach(manager);
        }

        if (_manager == null)
        {
            return;
        }

        _applyingModState = true;
        try
        {
            _manager.SetStopDayLoop(_gamePaused || _userPaused);
        }
        finally
        {
            _applyingModState = false;
        }
    }

    [HarmonyPrefix]
    private static void PreserveGamePause(DayNightManager __instance, ref bool status)
    {
        if (_applyingModState)
        {
            return;
        }

        if (_manager != __instance)
        {
            _manager = __instance;
            _gamePaused = false;
        }

        _gamePaused = status;
        status = _gamePaused || _userPaused;
    }
}
