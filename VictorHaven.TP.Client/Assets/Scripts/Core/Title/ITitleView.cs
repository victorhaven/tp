using System;

namespace Core.Title
{
    public interface ITitleView
    {
        event Action StartButtonClicked;
        void SetVersionText(string versionText);
    }
}
