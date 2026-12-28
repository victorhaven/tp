using System;

namespace Core.Menu
{
    public interface IMenuWindowView
    {
        event Action CloseButtonClicked;
        void Close();
    }
}
