using UnityEngine;
using TMPro;

public class BuildStamp : MonoBehaviour
{
    public TMP_Text label;

    void Start()
    {
        string guid = Application.buildGUID;
        string id = guid.Length > 8 ? guid.Substring(0, 8) : guid;
        double Hz = Screen.currentResolution.refreshRateRatio.value;
        label.text =
        $"Build {id} ({Application.version})\n"
        + $"{SystemInfo.deviceModel}\n"
        + $"{SystemInfo.operatingSystem}\n"
        + $"{SystemInfo.systemMemorySize} MB RAM\n"
        +$"{Screen.width}x{Screen.height} @ {Hz:0.##} Hz";
    Debug.Log($"Build {id} ({Application.version})\n"
        + $"{SystemInfo.deviceModel}\n"
        + $"{SystemInfo.operatingSystem}\n"
        + $"{SystemInfo.systemMemorySize} MB RAM\n"
        +$"{Screen.width}x{Screen.height} @ {Hz:0.##} Hz");
    }
}
