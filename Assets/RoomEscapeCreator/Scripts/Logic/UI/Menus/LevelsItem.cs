using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoomScape
{
    public class LevelsItem : MonoBehaviour
    {
        public GameObject container = null;
        public Image levelImage = null;
        public RTLTMPro.RTLTextMeshPro levelText = null;
        public Button Clickable = null;
        public GameObject Lock = null;
        public GameObject Verified = null;
        public long LevelId;

        private bool _IsLocked = false;
        public bool IsLocked
        {
            get
            {
                return _IsLocked;
            }
            set
            {
                if (_IsLocked != value)
                {
#if UNITY_EDITOR
                    _IsLocked = false;
                    Lock.gameObject.SetActive(false);
#else
                _IsLocked = value;
                Lock.gameObject.SetActive(value);
#endif
                }
            }
        }
        private bool _IsVerified = false;
        public bool IsVerified
        {
            get
            {
                return _IsVerified;
            }
            set
            {
                if (_IsVerified != value)
                {
                    _IsVerified = value;
                    Verified.gameObject.SetActive(value);
                }
            }
        }

        public bool Portrait { set; get; }

        public virtual void Start()
        {
            Clickable.onClick.AddListener(() =>
            {
                if (IsLocked)
                    return;
                LevelManager.Instance.LoadLevel(1, LevelId, isLevelPortrait: Portrait);
            });
        }
    }
}