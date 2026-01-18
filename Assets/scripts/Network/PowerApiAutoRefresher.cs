using UnityEngine;
using System.Collections;

public class PowerApiAutoRefresher : MonoBehaviour
{
    [Header("API")]
    public string apiUrl;
    public float refreshInterval = 5f;

    [Header("Dispatcher")]
    public PowerDataDispatcher dispatcher;

    private PowerApiFetcher fetcher;

    void Awake()
    {
        fetcher = new PowerApiFetcher();
    }

    void Start()
    {
        StartCoroutine(RefreshLoop());
    }

    IEnumerator RefreshLoop()
    {
        while (true)
        {
            yield return StartCoroutine(
                fetcher.Fetch(apiUrl, dispatcher.HandleRawJson)
            );

            yield return new WaitForSeconds(refreshInterval);
        }
    }
}
