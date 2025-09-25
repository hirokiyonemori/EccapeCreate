using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace RoomScape
{
    public class NetworkManager : MonoBehaviour
    {
        private static readonly DateTime UnixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        public static long GetCurrentUnixTimestampMillis()
        {
            return (long)(DateTime.UtcNow - UnixEpoch).TotalMilliseconds;
        }
        public static DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddMilliseconds(unixTimeStamp);
            return dtDateTime;
        }

        public static NetworkManager Instance = null;
        public string ServerAddress = "";

        public class NetworkResponse<T>
        {
            public long ResponseCode { get; set; }
            public T Data { get; set; }
        }

        private long serverTime = 0;
        private long serverTimeSaveTime = 0;
        private long bestPingTime = 999999999;
        public long ServerTime
        {
            get
            {
                return serverTime + (GetCurrentUnixTimestampMillis() - serverTimeSaveTime);
            }
        }

        public bool ShowErrors = false;

        void Awake()
        {
            DontDestroyOnLoad(gameObject);
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        void Start()
        {

        }

        public async Task<NetworkResponse<T>> Get<T>(string url, Dictionary<string, string> parameters = null, Dictionary<string, string> headers = null)
        {
            var startTime = GetCurrentUnixTimestampMillis();

            url = ServerAddress + url;
            if (parameters != null && parameters.Count > 0)
            {
                List<string> paramsValues = new List<string>();
                foreach (var entry in parameters)
                    paramsValues.Add($"{entry.Key}={entry.Value}");
                url += "?" + string.Join("&", paramsValues);
            }
            UnityWebRequest request = UnityWebRequest.Get(url);
            if (headers != null)
            {
                foreach (var param in headers)
                    request.SetRequestHeader(param.Key, param.Value);
            }
            var response = request.SendWebRequest();
            while (!response.isDone)
                await Task.Delay(10);
            if (response.webRequest.result == UnityWebRequest.Result.Success)
            {
                var endTime = GetCurrentUnixTimestampMillis();
                var ping = (endTime - startTime) / 2;
                if (ping < bestPingTime)
                {
                    var t = response.webRequest.GetRequestHeader("ServerTime");
                    if (!string.IsNullOrWhiteSpace(t))
                    {
                        serverTime = Convert.ToInt64(t) + ping;
                        serverTimeSaveTime = GetCurrentUnixTimestampMillis();
                        bestPingTime = ping;
                    }
                }

                var resText = response.webRequest.downloadHandler.text;
                if (!string.IsNullOrWhiteSpace(resText))
                {
                    var res = JsonConvert.DeserializeObject<T>(resText);
                    return new NetworkResponse<T>()
                    {
                        ResponseCode = response.webRequest.responseCode,
                        Data = res,
                    };
                }
                return new NetworkResponse<T>()
                {
                    ResponseCode = response.webRequest.responseCode,
                    Data = default(T),
                };
            }
            if (ShowErrors)
            {
                Debug.LogError(url);
                Debug.LogError(response.webRequest.result);
                Debug.LogError(response.webRequest.error);
            }
            return new NetworkResponse<T>()
            {
                ResponseCode = response.webRequest.responseCode,
                Data = default(T),
            };
        }

        public async Task<NetworkResponse<T>> Post<T>(string url, Dictionary<string, object> parameters = null, Dictionary<string, string> headers = null)
        {
            var startTime = GetCurrentUnixTimestampMillis();

            url = ServerAddress + url;

            var postData = "";
            if (parameters != null)
                postData = JsonConvert.SerializeObject(parameters);

            UnityWebRequest request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(postData);
            UploadHandlerRaw uH = new UploadHandlerRaw(bytes);
            uH.contentType = "application/json"; //this is ignored?
            request.uploadHandler = uH;
            request.downloadHandler = new DownloadHandlerBuffer();
            if (headers != null)
            {
                foreach (var param in headers)
                    request.SetRequestHeader(param.Key, param.Value);
            }
            var response = request.SendWebRequest();
            while (!response.isDone)
                await Task.Delay(10);
            if (response.webRequest.result == UnityWebRequest.Result.Success)
            {
                var endTime = GetCurrentUnixTimestampMillis();
                var ping = (endTime - startTime) / 2;
                if (ping < bestPingTime)
                {
                    var t = response.webRequest.GetRequestHeader("ServerTime");
                    if (!string.IsNullOrWhiteSpace(t))
                    {
                        serverTime = Convert.ToInt64(t) + ping;
                        serverTimeSaveTime = GetCurrentUnixTimestampMillis();
                        bestPingTime = ping;
                    }
                }

                var resText = response.webRequest.downloadHandler.text;
                if (!string.IsNullOrWhiteSpace(resText))
                {
                    var res = JsonConvert.DeserializeObject<T>(resText);
                    return new NetworkResponse<T>()
                    {
                        ResponseCode = response.webRequest.responseCode,
                        Data = res,
                    };
                }
                return new NetworkResponse<T>()
                {
                    ResponseCode = response.webRequest.responseCode,
                    Data = default(T),
                };
            }
            if (ShowErrors)
            {
                Debug.LogError(url);
                Debug.LogError(response.webRequest.result);
                Debug.LogError(response.webRequest.error);
                Debug.LogError(JsonConvert.SerializeObject(parameters));
            }
            return new NetworkResponse<T>()
            {
                ResponseCode = response.webRequest.responseCode,
                Data = default(T),
            };
        }
    }
}