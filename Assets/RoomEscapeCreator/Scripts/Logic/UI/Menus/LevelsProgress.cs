using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class LevelsProgress : MonoBehaviour
    {
        public Transform NormalPointsContainer = null;
        public Transform GreenPointsContainer = null;
        public Transform YellowPointsContainer = null;
        public GameObject NormalBigPointPrefab = null;
        public GameObject NormalSmallPointPrefab = null;
        public GameObject GreenBigPointPrefab = null;
        public GameObject GreenSmallPointPrefab = null;
        public GameObject YellowBigPointPrefab = null;
        public GameObject YellowSmallPointPrefab = null;
        public Image GreenProgress = null;
        public Image YellowProgress = null;

        public float progressFirstStepWidth = 0;
        public RectTransform thisTransform = null;
        public float progressItemWidth = 100;

        private List<GameObject> points = new List<GameObject>();
        void Start()
        {
        }

        public void SetData(int levelCount, List<int> checkPoints, int currentLevel)
        {
#if !UNITY_EDITOR
        foreach (GameObject child in points)
            Destroy(child);
#else
            if (!Application.isPlaying)
            {
                foreach (GameObject child in points)
                    DestroyImmediate(child);
            }
            else
            {
                foreach (GameObject child in points)
                    Destroy(child);
            }
#endif

            if (levelCount > 2)
            {
                for (int i = 0; i < levelCount - 2; i++)
                {
                    if (checkPoints.Contains(i + 2))
                    {
                        points.Add(Instantiate(NormalBigPointPrefab, NormalPointsContainer));
                        points.Add(Instantiate(GreenBigPointPrefab, GreenPointsContainer));
                        points.Add(Instantiate(YellowBigPointPrefab, YellowPointsContainer));
                    }
                    else
                    {
                        points.Add(Instantiate(NormalSmallPointPrefab, NormalPointsContainer));
                        points.Add(Instantiate(GreenSmallPointPrefab, GreenPointsContainer));
                        points.Add(Instantiate(YellowSmallPointPrefab, YellowPointsContainer));
                    }
                }

                thisTransform.sizeDelta = new Vector2(progressItemWidth * (levelCount - 1), thisTransform.sizeDelta.y);

                var value = GetBarAmountForStep(levelCount, currentLevel);
                GreenProgress.fillAmount = value;
                YellowProgress.fillAmount = value;

            }
            else
            {

            }
        }


        private float GetBarAmountForStep(int stepCount, int step)
        {
            if (step <= 0)
            {
                return 0;
            }
            if (step == stepCount)
            {
                return 1;
            }

            step--;

            float stepBarWidth = 0;
            if (step >= 0)
                stepBarWidth += progressFirstStepWidth / thisTransform.sizeDelta.x;

            var progressStepWidth = (1.0f - stepBarWidth) / (stepCount - 1);

            //stepBarWidth += (stepBarWidth / 2);

            stepBarWidth += progressStepWidth * step;

            return stepBarWidth;
        }

#if UNITY_EDITOR
        public int testPointCount = 2;
        public List<int> testCheckPoints = new List<int>();
        public int testCurrentPoint = 0;
        [ContextMenu("Refresh")]
        private void Refresh()
        {
            SetData(testPointCount, testCheckPoints, testCurrentPoint);
        }
        [ContextMenu("Clear")]
        private void Clear()
        {
            SetData(0, null, 0);
        }

#endif
    }
}