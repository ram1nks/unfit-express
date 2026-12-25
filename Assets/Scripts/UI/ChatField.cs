// Written with Claude; edited by Ahmet: chat input field
using UnityEngine.UI;

namespace UnfitExpress.UI
{
    /// <summary>Input field that puts the caret at the end on focus, instead of selecting text the next key would erase.</summary>
    public sealed class ChatField : InputField
    {
        protected override void LateUpdate()
        {
            bool wasFocused = isFocused;
            base.LateUpdate();
            if (!wasFocused && isFocused)
            {
                MoveTextEnd(false);
            }
        }
    }
}
