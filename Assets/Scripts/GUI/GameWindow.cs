using System;
using Player;
using UnityEngine;
using UnityEngine.UI;

namespace GUI
{
    public class GameWindow : MonoBehaviour, IPlayerGUIInput
    {
        [SerializeField]
        private HoldableButton left;
        [SerializeField]
        private HoldableButton right;
        [SerializeField]
        private Button jump;

        public event Action JumpClicked;

        public bool IsLeftPressed => left.IsDown;
        public bool IsRightPressed => right.IsDown;

        private void Awake()
        {
            jump.onClick.AddListener(() =>
            {
                JumpClicked?.Invoke();
            });
        }
    }
}
