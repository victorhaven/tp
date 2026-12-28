using System;

namespace Core.Language
{
    public interface ILanguageSwitcher
    {
        string ActiveLanguageCode { get; }
        event Action<string> ActiveLanguageChanged;
        bool TrySwitchLanguage(string languageCode);
    }
}
