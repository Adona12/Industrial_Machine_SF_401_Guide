using UnityEngine;
using TMPro;
using System;

[Serializable]
public class Metric
{
    public float value;
}

[Serializable]
public class ApiResponse
{
    public Metric Voltage;
    public Metric Current;
    public Metric Power;
    public Metric PowerFactor;
    public Metric AirFlow;
    public Metric BusyTime;
    public Metric bCycle;
}

public class PowerDataDispatcher : MonoBehaviour
{
    [Header("Primary Metrics")]
    public TextMeshProUGUI voltageText;
    public TextMeshProUGUI currentText;
    public TextMeshProUGUI powerText;

    [Header("Secondary Metrics")]
    public TextMeshProUGUI powerFactorText;
    public TextMeshProUGUI airFlowText;
    public TextMeshProUGUI busyTimeText;

    [Header("Status")]
    public TextMeshProUGUI statusText;

    public void HandleRawJson(string json)
    {
        ApiResponse data = JsonUtility.FromJson<ApiResponse>(json);

        if (data == null)
        {
            voltageText.text = "null";
        }
        ;

        voltageText.text = $"{data.Voltage.value:F1} V";
        currentText.text = $"{data.Current.value:F2} A";
        powerText.text = $"{data.Power.value:F0} W";

        powerFactorText.text = $"{data.PowerFactor.value:F2} PF";
        airFlowText.text = $"{data.AirFlow.value:F1} m³/s";
        busyTimeText.text = $"{data.BusyTime.value:F0} s";

        statusText.text = data.bCycle.value > 0 ? "Busy" : "Normal";
        statusText.color = data.bCycle.value > 0 ? Color.red : Color.green;
    }
}
