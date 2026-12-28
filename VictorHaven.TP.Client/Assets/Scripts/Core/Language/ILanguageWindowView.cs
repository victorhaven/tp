using System;

namespace Core.Language
{
    public interface ILanguageWindowView
    {
        event Action<string> LanguageOptionClicked;
        event Action CloseButtonClicked;
        void SetSelectedLanguage(string languageCode);
        void Close();
    }
}
