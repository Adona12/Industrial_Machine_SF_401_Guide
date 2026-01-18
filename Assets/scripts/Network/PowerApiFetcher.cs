using UnityEngine.Networking;
using System.Collections;

public class PowerApiFetcher
{
    public IEnumerator Fetch(string url, System.Action<string> onSuccess)
    {
        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
                onSuccess?.Invoke(req.downloadHandler.text);
        }
    }
}
