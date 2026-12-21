namespace Line98.Core
{
    /// <summary>Where the best score lives. The core does not care how it is stored.</summary>
    public interface IHighScoreRepository
    {
        int Load();
        void Save(int score);
    }
}
