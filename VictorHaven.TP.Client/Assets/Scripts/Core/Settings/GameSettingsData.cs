using System;

namespace Core.Settings
{
    public readonly struct GameSettingsData : IEquatable<GameSettingsData>
    {
        public static GameSettingsData Default => new GameSettingsData(isBgmEnabled: true, isSfxEnabled: true, languageCode: null);

        public bool IsBgmEnabled { get; }
        public bool IsSfxEnabled { get; }
        public string LanguageCode { get; }

        public GameSettingsData(bool isBgmEnabled, bool isSfxEnabled, string languageCode)
        {
            IsBgmEnabled = isBgmEnabled;
            IsSfxEnabled = isSfxEnabled;
            LanguageCode = string.IsNullOrWhiteSpace(languageCode) ? null : languageCode.Trim();
        }

        public bool Equals(GameSettingsData other)
        {
            return IsBgmEnabled == other.IsBgmEnabled
                && IsSfxEnabled == other.IsSfxEnabled
                && string.Equals(LanguageCode, other.LanguageCode, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            return obj is GameSettingsData other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                IsBgmEnabled,
                IsSfxEnabled,
                LanguageCode == null ? 0 : StringComparer.Ordinal.GetHashCode(LanguageCode));
        }

        public static bool operator ==(GameSettingsData left, GameSettingsData right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(GameSettingsData left, GameSettingsData right)
        {
            return !left.Equals(right);
        }
    }
}
