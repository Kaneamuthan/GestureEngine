using System;
using UnityEngine;

namespace GestureEngine
{
    public enum GEngineLanguage
    {
        English = 0,
        Tamil = 1,
        Hindi = 2
    }

    [Serializable]
    public class LocalizedText
    {
        [TextArea(2, 5)]
        public string english = "";

        [TextArea(2, 5)]
        public string tamil = "";

        [TextArea(2, 5)]
        public string hindi = "";

        public LocalizedText()
        {
            english = "";
            tamil = "";
            hindi = "";
        }

        public LocalizedText(
            string en,
            string ta,
            string hi)
        {
            english = en;
            tamil = ta;
            hindi = hi;
        }

        public string Get(GEngineLanguage language)
        {
            switch (language)
            {
                case GEngineLanguage.Tamil:
                    return string.IsNullOrWhiteSpace(tamil)
                        ? english
                        : tamil;

                case GEngineLanguage.Hindi:
                    return string.IsNullOrWhiteSpace(hindi)
                        ? english
                        : hindi;

                case GEngineLanguage.English:
                default:
                    return english;
            }
        }

        public override string ToString()
        {
            return english;
        }
    }
}