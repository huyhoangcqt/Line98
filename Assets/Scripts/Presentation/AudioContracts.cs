using System;
using System.Collections.Generic;

namespace Line98.Presentation
{
    /// <summary>One adjustable volume, for example music or sound effects.</summary>
    public interface IVolumeSetting
    {
        event Action Changed;

        bool IsOn { get; set; }

        /// <summary>0 to 1. Kept while the setting is off.</summary>
        float Volume { get; set; }

        /// <summary>What should be heard: the volume, or 0 when off.</summary>
        float Level { get; }
    }

    /// <summary>Which background track the player chose.</summary>
    public interface ITrackSetting
    {
        event Action Changed;

        int Index { get; set; }
    }

    public interface IMusicLibrary
    {
        IReadOnlyList<string> TrackTitles { get; }
    }
}
