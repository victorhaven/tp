using System;

namespace Core.Settings
{
    public sealed class GameSettings
    {
        private readonly IGameSettingsRepository _repository;
        private bool _isBgmEnabled;
        private bool _isSfxEnabled;
        private string _languageCode;

        public bool IsBgmEnabled => _isBgmEnabled;
        public bool IsSfxEnabled => _isSfxEnabled;
        public string LanguageCode => _languageCode;

        public event Action<bool> BgmEnabledChanged;
        public event Action<bool> SfxEnabledChanged;
        public event Action<string> LanguageCodeChanged;

        public GameSettings(GameSettingsData initialData, IGameSettingsRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _isBgmEnabled = initialData.IsBgmEnabled;
            _isSfxEnabled = initialData.IsSfxEnabled;
            _languageCode = initialData.LanguageCode;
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

            var updated = new GameSettingsData(isEnabled, _isSfxEnabled, _languageCode);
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

            var updated = new GameSettingsData(_isBgmEnabled, isEnabled, _languageCode);
            _repository.Save(updated);
            _isSfxEnabled = isEnabled;
            SfxEnabledChanged?.Invoke(isEnabled);
        }

        public void SetLanguageCode(string languageCode)
        {
            if (string.IsNullOrWhiteSpace(languageCode))
            {
                throw new ArgumentException("Language code must not be null or whitespace.", nameof(languageCode));
            }

            string normalized = languageCode.Trim();
            if (string.Equals(_languageCode, normalized, StringComparison.Ordinal))
            {
                return;
            }

            var updated = new GameSettingsData(_isBgmEnabled, _isSfxEnabled, normalized);
            _repository.Save(updated);
            _languageCode = normalized;
            LanguageCodeChanged?.Invoke(normalized);
        }
    }
}
