using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class Sif401FeederPayload
{
    public int alarmState;  // 0 or 1
    public int alarmCode;   // number

    public bool MESINV_SIF401_bDp1;
    public bool MESINV_SIF401_bDp2;
    public bool MESINV_SIF401_bDp3;
    public bool MESINV_SIF401_bDp4;
    public bool MESINV_SIF401_bDp5;
    public bool MESINV_SIF401_bDpmin;
}

public class Sif401Placeholders : MonoBehaviour
{
    [Header("Network")]
    public string apiUrl = "http://localhost:1880/machine/data";
    public float refreshInterval = 1f;
    public bool useFakeData = true;  // set to false later when HTTP is ready

    [Header("Feeder indicators (1–5)")]
    public Renderer feeder1Renderer;
    public Renderer feeder2Renderer;
    public Renderer feeder3Renderer;
    public Renderer feeder4Renderer;
    public Renderer feeder5Renderer;
    public Color feederPresentColor = Color.green;
    public Color feederEmptyColor = Color.red;

    [Header("Pallet minimum indicator")]
    public Renderer palletsMinRenderer;
    public Color palletsOkColor = Color.green;
    public Color palletsLowColor = Color.yellow;

    [Header("Alarm indicator")]
    public Renderer alarmRenderer;
    public Color alarmOffColor = Color.black;
    public Color alarmOnColor = Color.red;

    private Sif401FeederPayload latest = new Sif401FeederPayload();

    private void Start()
    {
        if (useFakeData)
            StartCoroutine(FakeDataLoop());
        else
            StartCoroutine(DataPollingLoop());
    }

    // ------------ DATA (FAKE FOR NOW) ------------

    private IEnumerator FakeDataLoop()
    {
        while (true)
        {
            float t = Time.time;

            // Feeders randomly toggling
            latest.MESINV_SIF401_bDp1 = Mathf.Sin(t * 0.8f) > 0;
            latest.MESINV_SIF401_bDp2 = Mathf.Sin(t * 0.9f) > 0;
            latest.MESINV_SIF401_bDp3 = Mathf.Sin(t * 1.0f) > 0;
            latest.MESINV_SIF401_bDp4 = Mathf.Sin(t * 1.1f) > 0;
            latest.MESINV_SIF401_bDp5 = Mathf.Sin(t * 1.2f) > 0;

            // Pallets minimum OK most of the time, low in short dips
            latest.MESINV_SIF401_bDpmin = (t % 15f) > 3f;

            // Alarm every ~25–30 s
            float cycle = t % 30f;
            latest.alarmState = (cycle > 20f) ? 1 : 0;
            latest.alarmCode = latest.alarmState == 1 ? 101 : 0;

            UpdateVisuals(latest);

            yield return new WaitForSeconds(refreshInterval);
        }
    }

    private IEnumerator DataPollingLoop()
    {
        while (true)
        {
            using (UnityWebRequest www = UnityWebRequest.Get(apiUrl))
            {
                yield return www.SendWebRequest();

                if (www.result == UnityWebRequest.Result.Success)
                {
                    string json = www.downloadHandler.text;
                    try
                    {
                        latest = JsonUtility.FromJson<Sif401FeederPayload>(json);
                        UpdateVisuals(latest);
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogWarning("JSON parse error: " + e.Message);
                    }
                }
                else
                {
                    Debug.LogWarning("HTTP error: " + www.error);
                }
            }

            yield return new WaitForSeconds(refreshInterval);
        }
    }

    // ------------ VISUALS ------------

    private void UpdateVisuals(Sif401FeederPayload d)
    {
        // Feeders: green if container present, red if empty
        SetFeederColor(feeder1Renderer, d.MESINV_SIF401_bDp1);
        SetFeederColor(feeder2Renderer, d.MESINV_SIF401_bDp2);
        SetFeederColor(feeder3Renderer, d.MESINV_SIF401_bDp3);
        SetFeederColor(feeder4Renderer, d.MESINV_SIF401_bDp4);
        SetFeederColor(feeder5Renderer, d.MESINV_SIF401_bDp5);

        // Pallet minimum
        if (palletsMinRenderer != null)
        {
            palletsMinRenderer.material.color =
                d.MESINV_SIF401_bDpmin ? palletsOkColor : palletsLowColor;
        }

        // Alarm: blink red when on
        if (alarmRenderer != null)
        {
            if (d.alarmState != 0)
            {
                float blink = Mathf.Abs(Mathf.Sin(Time.time * 8f));
                Color c = Color.Lerp(alarmOffColor, alarmOnColor, blink);
                alarmRenderer.material.color = c;
            }
            else
            {
                alarmRenderer.material.color = alarmOffColor;
            }
        }
    }

    private void SetFeederColor(Renderer r, bool present)
    {
        if (r == null) return;
        r.material.color = present ? feederPresentColor : feederEmptyColor;
    }
}
