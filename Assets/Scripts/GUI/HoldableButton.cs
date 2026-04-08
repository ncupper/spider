using UnityEngine.UI;

namespace GUI
{
    public class HoldableButton : Button
    {
        public bool IsDown => IsPressed();
    }
}
