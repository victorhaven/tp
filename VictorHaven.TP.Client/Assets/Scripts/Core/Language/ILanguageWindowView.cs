using System;

namespace Core.Language
{
    public interface ILanguageWindowView
    {
        event Action CloseButtonClicked;
        void Close();
    }
}
