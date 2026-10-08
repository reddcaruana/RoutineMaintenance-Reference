using Game.Core;
using UnityEngine;

namespace Game.World
{
    // A code is a string because every digit matters.
    // Storing 0123 as a number would lose the first zero.
    public class PasscodeManager : Singleton<PasscodeManager>
    {
        private const string Digits = "0123456789";

        [SerializeField, Min(0)] private int length = 4;

        public string Value { get; private set; }

        public int Length => length;

        public void SetPasscode(string value) => Value = value;

        public string Generate()
        {
            var code = string.Empty;
            for (var i = 0; i < length; i++)
            {
                var index = Random.Range(0, Digits.Length);
                code += Digits[index];
            }

            return code;
        }

        public bool Matches(string input) => input == Value;
    }
}
