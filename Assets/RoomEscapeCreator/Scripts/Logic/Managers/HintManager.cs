using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Newtonsoft.Json.Linq;

namespace RoomScape
{
    public class HintManager : MonoBehaviour
    {
        public static HintManager Instance { get; private set; }

        [System.Serializable]
        public class HintData
        {
            public string objectId;
            public string hintText;
            public string answerText;
            public int tipOrder;
            public bool isUsed = false;
        }

        [SerializeField] private List<HintData> hints = new List<HintData>();
        [SerializeField] private string currentLevelId = "1";

        public event Action<HintData> OnHintUsed;
        public event Action<HintData> OnAnswerShown;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void AddHint(string objectId, string hintText, string answerText, int tipOrder = 0)
        {
            var existingHint = hints.FirstOrDefault(h => h.objectId == objectId);
            if (existingHint != null)
            {
                existingHint.hintText = hintText;
                existingHint.answerText = answerText;
                existingHint.tipOrder = tipOrder;
            }
            else
            {
                hints.Add(new HintData
                {
                    objectId = objectId,
                    hintText = hintText,
                    answerText = answerText,
                    tipOrder = tipOrder
                });
            }
        }

        public HintData GetHint(string objectId)
        {
            return hints.FirstOrDefault(h => h.objectId == objectId);
        }

        public HintData GetNextAvailableHint()
        {
            return hints.Where(h => !h.isUsed)
                       .OrderBy(h => h.tipOrder)
                       .FirstOrDefault();
        }

        public async void ShowHint(string objectId)
        {
            var hint = GetHint(objectId);
            if (hint != null && !hint.isUsed)
            {
                var result = await GameManager.Instance.UseTip(1);
                if (result)
                {
                    hint.isUsed = true;
                    
                    // CSVシステムにも使用済みをマーク
                    var hintDataManager = FindFirstObjectByType<HintDataManager>();
                    if (hintDataManager != null)
                    {
                        hintDataManager.MarkHintAsUsed(objectId);
                    }
                    
                    UIManager.Instance.ShowMessage(hint.hintText);
                    OnHintUsed?.Invoke(hint);
                }
                else
                {
                    UIManager.Instance.ShowMessage("TipUnavailable");
                }
            }
        }

        public void ShowAnswer(string objectId)
        {
            var hint = GetHint(objectId);
            if (hint != null)
            {
                UIManager.Instance.ShowMessage(hint.answerText);
                
                // CSVシステムにも答え表示を通知
                var hintDataManager = FindFirstObjectByType<HintDataManager>();
                if (hintDataManager != null)
                {
                    hintDataManager.ShowAnswer(objectId);
                }
                
                OnAnswerShown?.Invoke(hint);
            }
        }

        public void ResetHints()
        {
            foreach (var hint in hints)
            {
                hint.isUsed = false;
            }
            
            // CSVシステムのヒントもリセット
            var hintDataManager = FindFirstObjectByType<HintDataManager>();
            if (hintDataManager != null)
            {
                hintDataManager.ResetHintsForLevel(currentLevelId);
            }
        }

        public void LoadHintsFromLevel(string levelId)
        {
            currentLevelId = levelId;
            hints.Clear();

            // 新しいCSVシステムを使用してヒントデータを読み込む
            var hintDataManager = FindFirstObjectByType<HintDataManager>();
            if (hintDataManager != null)
            {
                var csvHints = hintDataManager.GetHintsForLevel(levelId);
                
                // CSVデータを既存のHintData形式に変換
                foreach (var csvHint in csvHints)
                {
                    var hint = new HintData
                    {
                        objectId = csvHint.objectId,
                        hintText = csvHint.hintText,
                        answerText = csvHint.answerText,
                        tipOrder = csvHint.tipOrder,
                        isUsed = csvHint.isUsed
                    };
                    hints.Add(hint);
                }

                Debug.Log($"CSVからレベル {levelId} のヒントデータを読み込みました: {hints.Count}件");
            }
            else
            {
                // フォールバック: デフォルトのヒントデータ
                LoadDefaultHintsForLevel(levelId);
            }
        }

        /// <summary>
        /// デフォルトのヒントデータを読み込む（CSVシステムが利用できない場合）
        /// </summary>
        private void LoadDefaultHintsForLevel(string levelId)
        {
            if (levelId == "1")
            {
                AddHint("key_1", "鍵がどこかに隠されているようです。", "鍵は本棚の後ろに隠されています。", 1);
                AddHint("door_1", "鍵を使ってドアを開けることができます。", "鍵をドアに使用してください。", 2);
                AddHint("book_1", "本を読むと何か手がかりが得られるかもしれません。", "本には暗号が書かれています。", 3);
            }
            else if (levelId == "2")
            {
                AddHint("safe_1", "金庫の暗証番号が必要です。", "暗証番号は本棚の本に書かれています。", 1);
                AddHint("code_book", "本を読んで暗証番号を見つけてください。", "本をクリックして暗証番号を確認してください。", 2);
                AddHint("safe_combination", "金庫に暗証番号を入力してください。", "暗証番号を入力して金庫を開けてください。", 3);
            }
            else
            {
                // デフォルトのヒントデータ
                AddHint("default_object", "何かを探してみてください。", "オブジェクトをクリックして操作してください。", 1);
            }
        }

        // ヒントデータをJSONから読み込む機能
        public void LoadHintsFromJson(string jsonData)
        {
            try
            {
                var hintList = JsonUtility.FromJson<HintList>(jsonData);
                hints.Clear();
                foreach (var hint in hintList.hints)
                {
                    hints.Add(hint);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to load hints from JSON: {e.Message}");
            }
        }

        // ヒントデータをJSONに保存する機能
        public string SaveHintsToJson()
        {
            try
            {
                var hintList = new HintList { hints = hints };
                return JsonUtility.ToJson(hintList, true);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to save hints to JSON: {e.Message}");
                return "";
            }
        }

        [System.Serializable]
        private class HintList
        {
            public List<HintData> hints = new List<HintData>();
        }

        public List<HintData> GetAllHints()
        {
            return new List<HintData>(hints);
        }

        public int GetAvailableHintCount()
        {
            return hints.Count(h => !h.isUsed);
        }
    }
}