using System;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class HintItem : MonoBehaviour
    {
        [SerializeField] private RTLTMPro.RTLTextMeshPro objectIdText;
        [SerializeField] private RTLTMPro.RTLTextMeshPro statusText;
        [SerializeField] private Button itemButton;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Color usedColor = Color.gray;
        [SerializeField] private Color availableColor = Color.white;

        private HintManager.HintData hintData;
        private Action<HintManager.HintData> onItemClicked;

        private void Start()
        {
            if (itemButton != null)
                itemButton.onClick.AddListener(OnItemClicked);
        }

        private void OnDestroy()
        {
            if (itemButton != null)
                itemButton.onClick.RemoveListener(OnItemClicked);
        }

        public void Initialize(HintManager.HintData hint, Action<HintManager.HintData> onClickCallback)
        {
            hintData = hint;
            onItemClicked = onClickCallback;
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (hintData == null)
                return;

            // オブジェクトIDを表示
            if (objectIdText != null)
                objectIdText.text = hintData.objectId;

            // ステータスを表示
            if (statusText != null)
            {
                statusText.text = hintData.isUsed ? "使用済み" : "利用可能";
                statusText.color = hintData.isUsed ? Color.gray : Color.green;
            }

            // 背景色を更新
            if (backgroundImage != null)
            {
                backgroundImage.color = hintData.isUsed ? usedColor : availableColor;
            }

            // ボタンの有効/無効を設定
            if (itemButton != null)
                itemButton.interactable = true;
        }

        private void OnItemClicked()
        {
            onItemClicked?.Invoke(hintData);
        }

        public void SetSelected(bool selected)
        {
            if (backgroundImage != null)
            {
                var color = hintData.isUsed ? usedColor : availableColor;
                if (selected)
                {
                    color = Color.yellow; // 選択時の色
                }
                backgroundImage.color = color;
            }
        }
    }
}