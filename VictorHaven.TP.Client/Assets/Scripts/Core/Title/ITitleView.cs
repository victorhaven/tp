using System;

namespace Core.Title
{
    public interface ITitleView
    {
        event Action StartButtonClicked;
        event Action MenuButtonClicked;
        void SetVersionText(string versionText);
        void PlayBgm();
        void StopBgm();
    }
}
