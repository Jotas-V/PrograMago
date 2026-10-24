using TMPro;

namespace PrograMago.UnityIntegration
{
    public sealed class CodeInputField : TMP_InputField
    {
        private bool pasting;

        protected override void Append(string value)
        {
            bool previous = pasting;
            pasting = true;
            try { base.Append(value); }
            finally { pasting = previous; }
        }

        protected override void Append(char value)
        {
            if (!pasting && value == '\n' && isFocused && interactable && !readOnly &&
                lineType == LineType.MultiLineNewline)
            {
                var session = GetComponent<CodeEditorSession>();
                if (session != null && session.InsertIndentedNewline()) return;
            }
            string before = text;
            int start = UnityEngine.Mathf.Min(selectionStringAnchorPosition, selectionStringFocusPosition);
            int end = UnityEngine.Mathf.Max(selectionStringAnchorPosition, selectionStringFocusPosition);
            base.Append(value);
            if (!pasting && text != before) GetComponent<CodeTypingPop>()?.Typed(before, start, end);
        }
    }
}
