using System;

namespace Core.Menu
{
    public interface IMenuWindowView
    {
        event Action<bool> BgmToggleChanged;
        event Action<bool> SfxToggleChanged;
        event Action LanguageButtonClicked;
        event Action GoToTitleButtonClicked;
        event Action CloseButtonClicked;
        void SetBgmEnabled(bool isEnabled);
        void SetSfxEnabled(bool isEnabled);
        void SetLanguageOptionVisible(bool isVisible);
        void SetGoToTitleButtonVisible(bool isVisible);
        void Close();
    }
}
