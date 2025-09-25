using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace RoomScape
{
    public class LevelTimer : MonoBehaviour
    {
        public Building building = null;
        public RTLTMPro.RTLTextMeshPro TimeText = null;
        private long remainingTime = -1;
        private bool isDone = false;

        void Awake()
        {
        }
        private void Update()
        {
#if EditMode
            if (building.EditMode)
                return;
#endif
            var rTime = building.RemainingSeconds();
            if (rTime != remainingTime)
            {
                remainingTime = rTime;
                TimeText.text = FormatRemainingTime(remainingTime);

                if (remainingTime <= 0 && building.PassedSeconds() > 0 && !isDone)
                {
                    isDone = true;
                    building.Fail();
                }
            }
        }

        public static string FormatRemainingTime(long remainingTime)
        {
            var seconds = remainingTime;
            var minutes = seconds / 60;
            seconds -= minutes * 60;

            return ConvertToFixedLength(minutes, 2) + ":" + ConvertToFixedLength(seconds, 2);
        }

        private static string ConvertToFixedLength(long number, int length)
        {
            var s = number.ToString();
            var builder = new StringBuilder();
            for (int i = 0; i < length - s.Length; i++)
                builder.Append("0");
            builder.Append(s);
            return builder.ToString();
        }
    }
}