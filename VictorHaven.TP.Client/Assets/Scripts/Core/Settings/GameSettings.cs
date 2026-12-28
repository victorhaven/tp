using System;

namespace Core.Settings
{
    public sealed class GameSettings
    {
        private readonly IGameSettingsRepository _repository;
        private bool _isBgmEnabled;
        private bool _isSfxEnabled;

        public bool IsBgmEnabled => _isBgmEnabled;
        public bool IsSfxEnabled => _isSfxEnabled;

        public event Action<bool> BgmEnabledChanged;
        public event Action<bool> SfxEnabledChanged;

        public GameSettings(GameSettingsData initialData, IGameSettingsRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _isBgmEnabled = initialData.IsBgmEnabled;
            _isSfxEnabled = initialData.IsSfxEnabled;
        }

        public static GameSettings Load(IGameSettingsRepository repository)
        {
            if (repository == null)
            {
                throw new ArgumentNullException(nameof(repository));
            }

            return new GameSettings(repository.Load(), repository);
        }

        public void SetBgmEnabled(bool isEnabled)
        {
            if (_isBgmEnabled == isEnabled)
            {
                return;
            }

            var updated = new GameSettingsData(isEnabled, _isSfxEnabled);
            _repository.Save(updated);
            _isBgmEnabled = isEnabled;
            BgmEnabledChanged?.Invoke(isEnabled);
        }

        public void SetSfxEnabled(bool isEnabled)
        {
            if (_isSfxEnabled == isEnabled)
            {
                return;
            }

            var updated = new GameSettingsData(_isBgmEnabled, isEnabled);
            _repository.Save(updated);
            _isSfxEnabled = isEnabled;
            SfxEnabledChanged?.Invoke(isEnabled);
        }
    }
}
