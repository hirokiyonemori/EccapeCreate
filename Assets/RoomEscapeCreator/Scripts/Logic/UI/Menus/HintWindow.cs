using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class HintWindow : Window
    {
        [Header("UI Elements")]
        [SerializeField] private RTLTMPro.RTLTextMeshPro hintTitleText;
        [SerializeField] private RTLTMPro.RTLTextMeshPro hintContentText;
        [SerializeField] private RTLTMPro.RTLTextMeshPro answerContentText;
        [SerializeField] private Button hintButton;
        [SerializeField] private Button answerButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private GameObject hintContainer;
        [SerializeField] private GameObject answerContainer;
        [SerializeField] private RTLTMPro.RTLTextMeshPro tipCountText;

        [Header("Hint Items")]
        [SerializeField] private Transform hintItemsContainer;
        [SerializeField] private HintItem hintItemPrefab;

        private List<HintItem> hintItems = new List<HintItem>();
        private HintManager.HintData currentHint;

        public override void Start()
        {
            base.Start();

            if (hintButton != null)
                hintButton.onClick.AddListener(OnHintButtonClicked);

            if (answerButton != null)
                answerButton.onClick.AddListener(OnAnswerButtonClicked);

            if (closeButton != null)
                closeButton.onClick.AddListener(OnCloseButtonClicked);

            if (HintManager.Instance != null)
            {
                HintManager.Instance.OnHintUsed += OnHintUsed;
                HintManager.Instance.OnAnswerShown += OnAnswerShown;
            }
        }

        public override void OnDestroy()
        {
            base.OnDestroy();

            if (hintButton != null)
                hintButton.onClick.RemoveListener(OnHintButtonClicked);

            if (answerButton != null)
                answerButton.onClick.RemoveListener(OnAnswerButtonClicked);

            if (closeButton != null)
                closeButton.onClick.RemoveListener(OnCloseButtonClicked);

            if (HintManager.Instance != null)
            {
                HintManager.Instance.OnHintUsed -= OnHintUsed;
                HintManager.Instance.OnAnswerShown -= OnAnswerShown;
            }
        }

        public override void OnActivate()
        {
            base.OnActivate();
            RefreshUI();
        }

        private void RefreshUI()
        {
            // ヒント数を更新
            if (tipCountText != null && GameManager.Instance != null && GameManager.Instance.CurrentPlayer != null)
            {
                var source = GameManager.Instance.CurrentPlayer.GetSource("Tip");
                if (source != null)
                {
                    tipCountText.text = $"ヒント: {source.Value}";
                }
            }

            // ヒントリストを更新
            RefreshHintList();
        }

        private void RefreshHintList()
        {
            // 既存のアイテムをクリア
            foreach (var item in hintItems)
            {
                if (item != null)
                    Destroy(item.gameObject);
            }
            hintItems.Clear();

            if (hintItemsContainer == null || hintItemPrefab == null || HintManager.Instance == null)
                return;

            var hints = HintManager.Instance.GetAllHints();
            foreach (var hint in hints)
            {
                var hintItem = Instantiate(hintItemPrefab, hintItemsContainer);
                hintItem.Initialize(hint, OnHintItemClicked);
                hintItems.Add(hintItem);
            }
        }

        private void OnHintItemClicked(HintManager.HintData hint)
        {
            currentHint = hint;

            if (hintTitleText != null)
                hintTitleText.text = $"ヒント: {hint.objectId}";

            if (hintContentText != null)
                hintContentText.text = hint.isUsed ? hint.hintText : "ヒントを使用して内容を確認してください。";

            if (answerContentText != null)
                answerContentText.text = hint.answerText;

            // ボタンの状態を更新
            if (hintButton != null)
                hintButton.interactable = !hint.isUsed;

            if (answerButton != null)
                answerButton.interactable = true;
        }

        private async void OnHintButtonClicked()
        {
            if (currentHint != null && !currentHint.isUsed && HintManager.Instance != null)
            {
                HintManager.Instance.ShowHint(currentHint.objectId);
            }
        }

        private void OnAnswerButtonClicked()
        {
            if (currentHint != null && HintManager.Instance != null)
            {
                HintManager.Instance.ShowAnswer(currentHint.objectId);
            }
        }

        private void OnCloseButtonClicked()
        {
            Close();
        }

        private void OnHintUsed(HintManager.HintData hint)
        {
            RefreshUI();

            if (currentHint != null && currentHint.objectId == hint.objectId)
            {
                if (hintContentText != null)
                    hintContentText.text = hint.hintText;

                if (hintButton != null)
                    hintButton.interactable = false;
            }
        }

        private void OnAnswerShown(HintManager.HintData hint)
        {
            // 答えが表示された時の処理
            Debug.Log($"Answer shown for {hint.objectId}");
        }
    }
}