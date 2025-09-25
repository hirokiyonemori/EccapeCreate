using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace RoomScape
{
    public static class CSVReader
    {
        /// <summary>
        /// CSVファイルを読み込んでList<Dictionary<string, string>>形式で返す
        /// </summary>
        /// <param name="filePath">CSVファイルのパス（Resourcesフォルダからの相対パス）</param>
        /// <returns>CSVデータのリスト</returns>
        public static List<Dictionary<string, string>> ReadCSV(string filePath)
        {
            List<Dictionary<string, string>> result = new List<Dictionary<string, string>>();
            
            try
            {
                // Resourcesフォルダからテキストファイルを読み込み
                TextAsset csvFile = Resources.Load<TextAsset>(filePath);
                
                if (csvFile == null)
                {
                    Debug.LogError($"CSVファイルが見つかりません: {filePath}");
                    return result;
                }

                string[] lines = csvFile.text.Split('\n');
                
                if (lines.Length < 2)
                {
                    Debug.LogError($"CSVファイルの形式が正しくありません: {filePath}");
                    return result;
                }

                // ヘッダー行を取得
                string[] headers = ParseCSVLine(lines[0]);
                
                // データ行を処理
                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i]))
                        continue;
                        
                    string[] values = ParseCSVLine(lines[i]);
                    
                    if (values.Length != headers.Length)
                    {
                        Debug.LogWarning($"行 {i + 1} の列数がヘッダーと一致しません: {filePath}");
                        continue;
                    }
                    
                    Dictionary<string, string> row = new Dictionary<string, string>();
                    for (int j = 0; j < headers.Length; j++)
                    {
                        row[headers[j]] = values[j];
                    }
                    
                    result.Add(row);
                }
                
                Debug.Log($"CSVファイルを正常に読み込みました: {filePath} ({result.Count}行)");
            }
            catch (Exception e)
            {
                Debug.LogError($"CSVファイルの読み込み中にエラーが発生しました: {filePath}\n{e.Message}");
            }
            
            return result;
        }

        /// <summary>
        /// CSVの1行を解析して配列に分割する（カンマ区切り、ダブルクォート対応）
        /// </summary>
        /// <param name="line">CSVの1行</param>
        /// <returns>分割された値の配列</returns>
        private static string[] ParseCSVLine(string line)
        {
            List<string> result = new List<string>();
            bool inQuotes = false;
            StringBuilder currentField = new StringBuilder();
            
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        // エスケープされたダブルクォート
                        currentField.Append('"');
                        i++; // 次の文字をスキップ
                    }
                    else
                    {
                        // クォートの開始/終了
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    // フィールドの区切り
                    result.Add(currentField.ToString().Trim());
                    currentField.Clear();
                }
                else
                {
                    currentField.Append(c);
                }
            }
            
            // 最後のフィールドを追加
            result.Add(currentField.ToString().Trim());
            
            return result.ToArray();
        }

        /// <summary>
        /// CSVファイルをStreamingAssetsフォルダから読み込む（実行時に変更可能）
        /// </summary>
        /// <param name="fileName">ファイル名</param>
        /// <returns>CSVデータのリスト</returns>
        public static List<Dictionary<string, string>> ReadCSVFromStreamingAssets(string fileName)
        {
            List<Dictionary<string, string>> result = new List<Dictionary<string, string>>();
            
            try
            {
                string filePath = Path.Combine(Application.streamingAssetsPath, fileName);
                
                if (!File.Exists(filePath))
                {
                    Debug.LogError($"StreamingAssetsフォルダにCSVファイルが見つかりません: {fileName}");
                    return result;
                }

                string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
                
                if (lines.Length < 2)
                {
                    Debug.LogError($"CSVファイルの形式が正しくありません: {fileName}");
                    return result;
                }

                // ヘッダー行を取得
                string[] headers = ParseCSVLine(lines[0]);
                
                // データ行を処理
                for (int i = 1; i < lines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(lines[i]))
                        continue;
                        
                    string[] values = ParseCSVLine(lines[i]);
                    
                    if (values.Length != headers.Length)
                    {
                        Debug.LogWarning($"行 {i + 1} の列数がヘッダーと一致しません: {fileName}");
                        continue;
                    }
                    
                    Dictionary<string, string> row = new Dictionary<string, string>();
                    for (int j = 0; j < headers.Length; j++)
                    {
                        row[headers[j]] = values[j];
                    }
                    
                    result.Add(row);
                }
                
                Debug.Log($"StreamingAssetsからCSVファイルを正常に読み込みました: {fileName} ({result.Count}行)");
            }
            catch (Exception e)
            {
                Debug.LogError($"StreamingAssetsからCSVファイルの読み込み中にエラーが発生しました: {fileName}\n{e.Message}");
            }
            
            return result;
        }
    }
}
