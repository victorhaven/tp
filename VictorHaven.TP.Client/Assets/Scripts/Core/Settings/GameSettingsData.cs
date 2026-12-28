using System;

namespace Core.Settings
{
    public readonly struct GameSettingsData : IEquatable<GameSettingsData>
    {
        public static GameSettingsData Default => new GameSettingsData(isBgmEnabled: true, isSfxEnabled: true);

        public bool IsBgmEnabled { get; }
        public bool IsSfxEnabled { get; }

        public GameSettingsData(bool isBgmEnabled, bool isSfxEnabled)
        {
            IsBgmEnabled = isBgmEnabled;
            IsSfxEnabled = isSfxEnabled;
        }

        public bool Equals(GameSettingsData other)
        {
            return IsBgmEnabled == other.IsBgmEnabled && IsSfxEnabled == other.IsSfxEnabled;
        }

        public override bool Equals(object obj)
        {
            return obj is GameSettingsData other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(IsBgmEnabled, IsSfxEnabled);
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
