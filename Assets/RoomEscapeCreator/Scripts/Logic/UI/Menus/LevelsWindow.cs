using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace RoomScape
{
    public class LevelsWindow : Window
    {
        public LevelsItem levelPrefab = null;
        public Transform levelsContainer = null;
        public HorizontalScrollSnap horizontalScrollSnap = null;
        public RectTransform viewport = null;

        public override void Start()
        {
            base.Start();
            bool usePortrait = Screen.width < Screen.height;
            if (usePortrait)
                viewport.sizeDelta = new Vector2(250, 400);
            var levels = LevelManager.Instance.GetLevels();
            int maxOpenLevel = 0;
            for (int i = 0; i < levels.Count; i++)
            {
                var levelInfo = levels[i];
                var level = Instantiate(levelPrefab, levelsContainer);
                level.LevelId = levelInfo.Id;
                level.levelImage.sprite = levelInfo.Banner;
                level.levelText.text = LocalizationManager.GetTranslation(levelInfo.Title);
                level.IsLocked = !LevelManager.Instance.IsLevelCompleted(levelInfo.Id);
                level.IsVerified = LevelManager.Instance.IsLevelCompletedAndVerified(levelInfo.Id);
                level.Portrait = levelInfo.Portrait;

                if (!level.IsLocked)
                    maxOpenLevel = Mathf.Max(maxOpenLevel, i);
            }
            horizontalScrollSnap.StartingScreen = maxOpenLevel;
            horizontalScrollSnap.GoToScreen(maxOpenLevel);
        }
        public override Task Closing()
        {
            WindowManager.Instance.CloseAll();
            WindowManager.Instance.ShowWindow("MainMenu");
            return base.Closing();
        }

    }
}