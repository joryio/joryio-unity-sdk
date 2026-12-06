using System;

namespace Joryio.Runtime
{
    /// <summary>
    /// The server's draw for a game block in an HTML in-app message (BACKLOG
    /// D586), through JoryioSDK.PlayInAppGame. Same fields as the native
    /// InAppGamePlayResponse on Android and iOS. Never an exception: any
    /// failure, including no network, arrives as ok = false with a reason.
    /// </summary>
    [Serializable]
    public class InAppGamePlayResponse
    {
        /// <summary>The server drew a prize (a losing segment is a prize too: win = false).</summary>
        public bool ok;

        /// <summary>The play's id, as sent.</summary>
        public string playId;

        /// <summary>The prize drawn.</summary>
        public string prizeId;

        /// <summary>The prize's index: the segment the wheel stops on.</summary>
        public int segment;

        /// <summary>A winning prize (false on a losing segment).</summary>
        public bool win;

        /// <summary>The coupon code to show, for a won coupon prize. Null otherwise.</summary>
        public string code;

        /// <summary>The player had already played this game: the same prize as then.</summary>
        public bool alreadyPlayed;

        /// <summary>
        /// Why there is no prize, when ok is false: sold_out, play_id_taken,
        /// not_available, expired, busy or invalid from the server; network or
        /// unavailable on the device.
        /// </summary>
        public string reason;

        /// <summary>The server's text for a refusal, in English.</summary>
        public string message;
    }
}
