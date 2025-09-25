using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RoomScape
{
    /// <summary>
    /// ヒントと答えのデータをCSVから管理するクラス
    /// </summary>
    public class HintDataManager : MonoBehaviour
    {
        public static HintDataManager Instance { get; private set; }

        [System.Serializable]
        public class HintData
        {
            public string levelId;
            public string objectId;
            public string hintText;
            public string answerText;
            public int tipOrder;
            public bool isUsed = false;
            public string category; // ヒントのカテゴリ（例：puzzle, item, door等）
            public string difficulty; // 難易度（easy, medium, hard）
        }

        [Header("CSV Settings")]
        [SerializeField] private string hintsCSVPath = "Data/HintsData";
        [SerializeField] private bool useStreamingAssets = false;
        [SerializeField] private string streamingAssetsFileName = "hints_data.csv";

        private Dictionary<string, List<HintData>> hintsByLevel = new Dictionary<string, List<HintData>>();
        private List<HintData> allHints = new List<HintData>();

        public event Action<HintData> OnHintUsed;
        public event Action<HintData> OnAnswerShown;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadHintsFromCSV();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// CSVファイルからヒントデータを読み込む
        /// </summary>
        public void LoadHintsFromCSV()
        {
            try
            {
                List<Dictionary<string, string>> csvData;
                
                if (useStreamingAssets)
                {
                    csvData = CSVReader.ReadCSVFromStreamingAssets(streamingAssetsFileName);
                }
                else
                {
                    csvData = CSVReader.ReadCSV(hintsCSVPath);
                }

                if (csvData == null || csvData.Count == 0)
                {
                    Debug.LogWarning("CSVデータが読み込めませんでした。デフォルトデータを使用します。");
                    LoadDefaultHints();
                    return;
                }

                // 既存のデータをクリア
                hintsByLevel.Clear();
                allHints.Clear();

                // CSVデータをHintDataオブジェクトに変換
                foreach (var row in csvData)
                {
                    try
                    {
                        var hintData = new HintData
                        {
                            levelId = GetStringValue(row, "levelId", ""),
                            objectId = GetStringValue(row, "objectId", ""),
                            hintText = GetStringValue(row, "hintText", ""),
                            answerText = GetStringValue(row, "answerText", ""),
                            tipOrder = GetIntValue(row, "tipOrder", 0),
                            category = GetStringValue(row, "category", ""),
                            difficulty = GetStringValue(row, "difficulty", "medium")
                        };

                        allHints.Add(hintData);

                        // レベル別に整理
                        if (!hintsByLevel.ContainsKey(hintData.levelId))
                        {
                            hintsByLevel[hintData.levelId] = new List<HintData>();
                        }
                        hintsByLevel[hintData.levelId].Add(hintData);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"ヒントデータの変換中にエラーが発生しました: {e.Message}");
                    }
                }

                Debug.Log($"ヒントデータを正常に読み込みました: {allHints.Count}件のヒント");
            }
            catch (Exception e)
            {
                Debug.LogError($"CSVからのヒントデータ読み込み中にエラーが発生しました: {e.Message}");
                LoadDefaultHints();
            }
        }

        /// <summary>
        /// 指定されたレベルのヒントデータを取得
        /// </summary>
        /// <param name="levelId">レベルID</param>
        /// <returns>ヒントデータのリスト</returns>
        public List<HintData> GetHintsForLevel(string levelId)
        {
            if (hintsByLevel.ContainsKey(levelId))
            {
                return hintsByLevel[levelId].ToList();
            }
            return new List<HintData>();
        }

        /// <summary>
        /// 指定されたオブジェクトのヒントデータを取得
        /// </summary>
        /// <param name="objectId">オブジェクトID</param>
        /// <returns>ヒントデータ</returns>
        public HintData GetHint(string objectId)
        {
            return allHints.FirstOrDefault(h => h.objectId == objectId);
        }

        /// <summary>
        /// 指定されたレベルの未使用ヒントを取得
        /// </summary>
        /// <param name="levelId">レベルID</param>
        /// <returns>未使用のヒントデータ</returns>
        public List<HintData> GetAvailableHintsForLevel(string levelId)
        {
            var levelHints = GetHintsForLevel(levelId);
            return levelHints.Where(h => !h.isUsed).OrderBy(h => h.tipOrder).ToList();
        }

        /// <summary>
        /// 次の利用可能なヒントを取得
        /// </summary>
        /// <param name="levelId">レベルID</param>
        /// <returns>次のヒントデータ</returns>
        public HintData GetNextAvailableHint(string levelId)
        {
            var availableHints = GetAvailableHintsForLevel(levelId);
            return availableHints.FirstOrDefault();
        }

        /// <summary>
        /// ヒントを使用済みにマーク
        /// </summary>
        /// <param name="objectId">オブジェクトID</param>
        public void MarkHintAsUsed(string objectId)
        {
            var hint = GetHint(objectId);
            if (hint != null && !hint.isUsed)
            {
                hint.isUsed = true;
                OnHintUsed?.Invoke(hint);
            }
        }

        /// <summary>
        /// 答えを表示
        /// </summary>
        /// <param name="objectId">オブジェクトID</param>
        public void ShowAnswer(string objectId)
        {
            var hint = GetHint(objectId);
            if (hint != null)
            {
                OnAnswerShown?.Invoke(hint);
            }
        }

        /// <summary>
        /// 指定されたレベルのヒントをリセット
        /// </summary>
        /// <param name="levelId">レベルID</param>
        public void ResetHintsForLevel(string levelId)
        {
            var levelHints = GetHintsForLevel(levelId);
            foreach (var hint in levelHints)
            {
                hint.isUsed = false;
            }
        }

        /// <summary>
        /// すべてのヒントをリセット
        /// </summary>
        public void ResetAllHints()
        {
            foreach (var hint in allHints)
            {
                hint.isUsed = false;
            }
        }

        /// <summary>
        /// カテゴリ別のヒントを取得
        /// </summary>
        /// <param name="levelId">レベルID</param>
        /// <param name="category">カテゴリ</param>
        /// <returns>カテゴリ別のヒントデータ</returns>
        public List<HintData> GetHintsByCategory(string levelId, string category)
        {
            var levelHints = GetHintsForLevel(levelId);
            return levelHints.Where(h => h.category == category).ToList();
        }

        /// <summary>
        /// 難易度別のヒントを取得
        /// </summary>
        /// <param name="levelId">レベルID</param>
        /// <param name="difficulty">難易度</param>
        /// <returns>難易度別のヒントデータ</returns>
        public List<HintData> GetHintsByDifficulty(string levelId, string difficulty)
        {
            var levelHints = GetHintsForLevel(levelId);
            return levelHints.Where(h => h.difficulty == difficulty).ToList();
        }

        /// <summary>
        /// デフォルトのヒントデータを読み込む（CSVが読み込めない場合のフォールバック）
        /// </summary>
        private void LoadDefaultHints()
        {
            hintsByLevel.Clear();
            allHints.Clear();

            // レベル1のデフォルトヒント
            var level1Hints = new List<HintData>
            {
                new HintData
                {
                    levelId = "1",
                    objectId = "key_1",
                    hintText = "鍵がどこかに隠されているようです。",
                    answerText = "鍵は本棚の後ろに隠されています。",
                    tipOrder = 1,
                    category = "item",
                    difficulty = "easy"
                },
                new HintData
                {
                    levelId = "1",
                    objectId = "door_1",
                    hintText = "鍵を使ってドアを開けることができます。",
                    answerText = "鍵をドアに使用してください。",
                    tipOrder = 2,
                    category = "door",
                    difficulty = "easy"
                },
                new HintData
                {
                    levelId = "1",
                    objectId = "book_1",
                    hintText = "本を読むと何か手がかりが得られるかもしれません。",
                    answerText = "本には暗号が書かれています。",
                    tipOrder = 3,
                    category = "puzzle",
                    difficulty = "medium"
                }
            };

            // レベル2のデフォルトヒント
            var level2Hints = new List<HintData>
            {
                new HintData
                {
                    levelId = "2",
                    objectId = "safe_1",
                    hintText = "金庫の暗証番号が必要です。",
                    answerText = "暗証番号は本棚の本に書かれています。",
                    tipOrder = 1,
                    category = "puzzle",
                    difficulty = "medium"
                },
                new HintData
                {
                    levelId = "2",
                    objectId = "code_book",
                    hintText = "本を読んで暗証番号を見つけてください。",
                    answerText = "本をクリックして暗証番号を確認してください。",
                    tipOrder = 2,
                    category = "item",
                    difficulty = "easy"
                },
                new HintData
                {
                    levelId = "2",
                    objectId = "safe_combination",
                    hintText = "金庫に暗証番号を入力してください。",
                    answerText = "暗証番号を入力して金庫を開けてください。",
                    tipOrder = 3,
                    category = "puzzle",
                    difficulty = "hard"
                }
            };

            // データを追加
            allHints.AddRange(level1Hints);
            allHints.AddRange(level2Hints);
            
            hintsByLevel["1"] = level1Hints;
            hintsByLevel["2"] = level2Hints;

            Debug.Log("デフォルトのヒントデータを読み込みました。");
        }

        /// <summary>
        /// CSVの文字列値を取得
        /// </summary>
        private string GetStringValue(Dictionary<string, string> row, string key, string defaultValue = "")
        {
            return row.ContainsKey(key) ? row[key] : defaultValue;
        }

        /// <summary>
        /// CSVの整数値を取得
        /// </summary>
        private int GetIntValue(Dictionary<string, string> row, string key, int defaultValue = 0)
        {
            if (row.ContainsKey(key) && int.TryParse(row[key], out int result))
            {
                return result;
            }
            return defaultValue;
        }
    }
}
