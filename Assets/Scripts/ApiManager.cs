using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ApiManager : MonoBehaviour
{
    private const string BASE_URL = "https://api.restful-api.dev/objects";

    public IEnumerator GetAll(System.Action<DataItem[]> onSuccess)
    {
        using (UnityWebRequest req = UnityWebRequest.Get(BASE_URL))
        {
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success)
            {
                string json = "{\"items\":" + req.downloadHandler.text + "}";
                var wrapper = JsonUtility.FromJson<Wrapper>(json);
                onSuccess?.Invoke(wrapper.items);
            }
            else Debug.LogError(req.error + " | " + req.url);
        }
    }

    public IEnumerator PostItem(string name, string data, System.Action<DataItem> onSuccess)
    {
        var payload = new
        {
            name = name,
            data = new { info = data }
        };
        string body = JsonUtility.ToJson(payload);
        byte[] bytes = Encoding.UTF8.GetBytes(body);

        using (UnityWebRequest req = new UnityWebRequest(BASE_URL, "POST"))
        {
            req.uploadHandler = new UploadHandlerRaw(bytes);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                var item = JsonUtility.FromJson<DataItem>(req.downloadHandler.text);
                onSuccess?.Invoke(item);
            }
            else Debug.LogError(req.error + " | " + req.url);
        }
    }

    public IEnumerator DeleteItem(string id, System.Action onSuccess)
    {
        using (UnityWebRequest req = UnityWebRequest.Delete(BASE_URL + "/" + id))
        {
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success)
                onSuccess?.Invoke();
            else Debug.LogError(req.error + " | " + req.url);
        }
    }

    public IEnumerator PutItem(string id, string name, string data, System.Action onSuccess)
    {
        var payload = new
        {
            name = name,
            data = new { info = data }
        };
        string body = JsonUtility.ToJson(payload);
        byte[] bytes = Encoding.UTF8.GetBytes(body);

        using (UnityWebRequest req = new UnityWebRequest(BASE_URL + "/" + id, "PUT"))
        {
            req.uploadHandler = new UploadHandlerRaw(bytes);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
                onSuccess?.Invoke();
            else Debug.LogError(req.error + " | " + req.url);
        }
    }

    [System.Serializable]
    private class Wrapper
    {
        public DataItem[] items;
    }
}
