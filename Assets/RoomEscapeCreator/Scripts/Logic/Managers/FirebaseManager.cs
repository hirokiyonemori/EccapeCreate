#if !UNITY_WSA
using System;
using System.Collections;
using System.Collections.Generic;
#if USE_FIREBASE
using Firebase;
using Firebase.Analytics;
#endif
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace GameToolkit.Analytics
{
    public class FirebaseManager : MonoBehaviour
    {
        public static FirebaseManager Instance = null;
        private string _FCMToken = "";
        public string FCMToken
        {
            get
            {
                return _FCMToken;
            }
        }

        public string DeviceId
        {
            get
            {
                return SystemInfo.deviceUniqueIdentifier;
            }
        }

        public string UserId = "";

        private bool isEnabled = true;
        private bool isFirebaseInited = false;
        private bool isInited = false;

        public event Action OnInited = null;
#if USE_FIREBASE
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
            if (Instance == null || Instance == this)
            {
                Firebase.Messaging.FirebaseMessaging.TokenReceived -= OnTokenReceived;
                Firebase.Messaging.FirebaseMessaging.MessageReceived -= OnMessageReceived;
                Firebase.Messaging.FirebaseMessaging.TokenReceived += OnTokenReceived;
                Firebase.Messaging.FirebaseMessaging.MessageReceived += OnMessageReceived;
                //if (GameManager.Instance.UseReporter)
                //    isEnabled = false;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        void OnDestroy()
        {
            Firebase.Messaging.FirebaseMessaging.TokenReceived -= OnTokenReceived;
            Firebase.Messaging.FirebaseMessaging.MessageReceived -= OnMessageReceived;
        }

        public async void InitFirebase()
        {
            Firebase.Crashlytics.Crashlytics.IsCrashlyticsCollectionEnabled = true;
            //await System.Threading.Tasks.Task.Delay(3000);
            if (!isEnabled)
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(false);
            else
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
            if (!isFirebaseInited)
            {
                Debug.Log("Initializing Firebase");
                isFirebaseInited = true;
                Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
                {
                    var dependencyStatus = task.Result;
                    Debug.Log("Initializing Firebase : " + dependencyStatus);
                    if (dependencyStatus == Firebase.DependencyStatus.Available)
                    {
                        if (string.IsNullOrEmpty(FCMToken))
                        {
                            TryToGetToken();
                        }
                    }
                    else
                    {
                        UnityEngine.Debug.LogError(System.String.Format(
                            "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
                        // Firebase Unity SDK is not safe to use here.
                    }
                });
            }
            else
            {
                if (string.IsNullOrEmpty(FCMToken))
                {
                    TryToGetToken();
                }
                else
                {
                    OnFirebaseTokenReceived(FCMToken);
                }
            }
        }

        private async void TryToGetToken()
        {
            await System.Threading.Tasks.Task.Delay(5000);
            string token = await Firebase.Messaging.FirebaseMessaging.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                OnFirebaseTokenReceived(token);
            }
        }

        public void OnTokenReceived(object sender, Firebase.Messaging.TokenReceivedEventArgs token)
        {
            OnFirebaseTokenReceived(token.Token);
        }
        private void OnFirebaseTokenReceived(string token)
        {
            UnityEngine.Debug.Log("Received Registration Token: " + token);
            _FCMToken = token;
            OnInited?.Invoke();

            GameManager.Instance.SetFCM(_FCMToken);
        }

        public void OnMessageReceived(object sender, Firebase.Messaging.MessageReceivedEventArgs e)
        {
            UnityEngine.Debug.Log("Received a new message from: " + e.Message.From);
        }

        public bool IsInited()
        {
            return isInited;
        }

        public void LogEvent(string name, string parameterName, string parameterValue)
        {
            if (isEnabled)
                FirebaseAnalytics.LogEvent(name, parameterName, parameterValue);
        }

        public void LogEvent(string name, string parameterName, double parameterValue)
        {
            if (isEnabled)
                FirebaseAnalytics.LogEvent(name, parameterName, parameterValue);
        }

        public void LogEvent(string name, string parameterName, long parameterValue)
        {
            if (isEnabled)
                FirebaseAnalytics.LogEvent(name, parameterName, parameterValue);
        }

        public void LogEvent(string name, string parameterName, int parameterValue)
        {
            if (isEnabled)
                FirebaseAnalytics.LogEvent(name, parameterName, parameterValue);
        }

        public void LogEvent(string name)
        {
            if (isEnabled)
                FirebaseAnalytics.LogEvent(name);
        }

        public void LogEvent(string name, params Parameter[] parameters)
        {
            if (isEnabled)
                FirebaseAnalytics.LogEvent(name, parameters);
        }

        public void SetUserId(string userid)
        {
            UserId = userid;
            if (isEnabled)
                FirebaseAnalytics.SetUserId(userid);
        }

        public void SetUserProperty(string name, string property)
        {
            if (isEnabled)
                FirebaseAnalytics.SetUserProperty(name, property);
        }
#endif
    }
}
#endif