using System;

namespace Player
{
    public interface IPlayerGUIInput
    {
        public event Action JumpClicked;

        public bool IsLeftPressed { get; }
        public bool IsRightPressed { get; }
    }
}
