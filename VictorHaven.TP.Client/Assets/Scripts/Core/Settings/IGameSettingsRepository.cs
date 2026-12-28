namespace Core.Settings
{
    public interface IGameSettingsRepository
    {
        GameSettingsData Load();
        void Save(GameSettingsData settings);
    }
}
