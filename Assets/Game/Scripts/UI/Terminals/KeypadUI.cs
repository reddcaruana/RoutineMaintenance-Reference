using System;
using System.Collections;
using System.Text;
using Game.Core;
using Game.World;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.UI.Terminals
{
    // A coroutine lets the keypad show feedback over time.
    // The Success event tells the exit when the code is correct.
    public class KeypadUI : BaseUI
    {
        public event Action Success;

        private string passcode = string.Empty;

        private Label passcodeLabel;
        private Label feedbackLabel;

        private Coroutine activeCoroutine;
        private bool editable = true;

        private void OnDisable()
        {
            if (activeCoroutine != null)
                StopCoroutine(activeCoroutine);

            activeCoroutine = null;
        }

        private void OnEnable() => Refresh();

        public void SetUnlocked(bool unlocked)
        {
            editable = !unlocked;
            Refresh();
        }

        private void Refresh()
        {
            passcode = string.Empty;
            if (feedbackLabel == null)
                return;

            feedbackLabel.visible = true;
            feedbackLabel.text = editable ? "Awaiting Input" : "DOOR UNLOCKED";
            UpdatePasscodeLabel();
        }

        protected override void UpdateUI(VisualElement rootElement)
        {
            passcodeLabel = rootElement.Q<Label>("Digits");
            feedbackLabel = rootElement.Q<Label>("Feedback");
            Refresh();

            var clear = rootElement.Q<Button>("Clear");
            clear.clicked += OnClearClicked;

            var enter = rootElement.Q<Button>("Enter");
            enter.clicked += OnEnterClicked;

            for (var i = 0; i < 10; i++)
            {
                // Each button needs its own digit when the click happens later.
                var num = i.ToString();

                var digit = rootElement.Q<Button>($"Digit{i}");
                digit.clicked += () => OnDigitPressed(num);
            }
        }

        private void OnClearClicked()
        {
            if (!editable || activeCoroutine != null)
                return;

            passcode = string.Empty;
            UpdatePasscodeLabel();
        }

        private void OnEnterClicked()
        {
            if (!editable || activeCoroutine != null)
                return;

            // Keep the running coroutine so another click cannot start a second check.
            activeCoroutine = StartCoroutine(CheckPasscodeRoutine());
        }

        private void OnDigitPressed(string digit)
        {
            if (!editable || activeCoroutine != null)
                return;

            if (passcode.Length >= PasscodeManager.Instance.Length)
                return;

            passcode += digit;
            UpdatePasscodeLabel();
        }

        private void UpdatePasscodeLabel()
        {
            // Build one display string with a space between digits and a blank for each missing digit.
            var sb = new StringBuilder();

            for (var i = 0; i < passcode.Length; i++)
            {
                if (i > 0)
                    sb.Append(' ');

                sb.Append(passcode[i]);
            }

            for (var i = passcode.Length; i < PasscodeManager.Instance.Length; i++)
            {
                if (sb.Length > 0)
                    sb.Append(' ');

                sb.Append('_');
            }

            passcodeLabel.text = sb.ToString();
        }

        private IEnumerator CheckPasscodeRoutine()
        {
            var shortDelay = new WaitForSeconds(0.5f);
            var longDelay = new WaitForSeconds(1.25f);
            feedbackLabel.text = "Validating...";

            for (var i = 0; i < 6; i++)
            {
                feedbackLabel.visible = !feedbackLabel.visible;
                yield return shortDelay;
            }

            feedbackLabel.visible = false;
            yield return longDelay;

            feedbackLabel.visible = true;
            if (PasscodeManager.Instance.Matches(passcode))
            {
                feedbackLabel.text = "DOOR UNLOCKED";
                editable = false;
                Success?.Invoke();
                yield break;
            }

            feedbackLabel.text = "INVALID CODE";
            yield return longDelay;

            feedbackLabel.text = "Awaiting Input";

            passcode = string.Empty;
            UpdatePasscodeLabel();

            activeCoroutine = null;
        }
    }
}
