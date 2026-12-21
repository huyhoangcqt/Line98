using Line98.Core;
using UnityEngine;

namespace Line98.Services
{
    /// <summary>Keeps the best score on the device with PlayerPrefs.</summary>
    public sealed class PlayerPrefsHighScoreRepository : IHighScoreRepository
    {
        private const string Key = "Line98.HighScore";

        public int Load()
        {
            return PlayerPrefs.GetInt(Key, 0);
        }

        public void Save(int score)
        {
            PlayerPrefs.SetInt(Key, score);
            PlayerPrefs.Save();
        }
    }
}
