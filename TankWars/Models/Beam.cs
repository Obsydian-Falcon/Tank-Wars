using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    //{"beam":0,"org":{"x":-144.24487352371216,"y":264.43469524383545},"dir":{"x":0.45973361932084461,"y":-0.88805686713529608},"owner":0}

    [JsonObject(MemberSerialization.OptIn)]
    public class Beam
    {
        // "0"
        [JsonProperty(PropertyName = "beam")]
        private int beam;
        // {"x":-144.24487352371216,"y":264.43469524383545}
        [JsonProperty(PropertyName = "org")]
        private Vector2D org;
        // {"x":0.45973361932084461,"y":-0.88805686713529608}
        [JsonProperty(PropertyName = "dir")]
        private Vector2D dir;
        // "3"
        [JsonProperty(PropertyName = "owner")]
        private int owner;

        public Beam(int beamID, Vector2D origin, Vector2D direction, int tankID)
        {
            // Unique beam ID
            beam = beamID;
            // Vector representing the origin
            org = origin;
            // Vector representing orientation
            dir = direction;
            // Tank ID of the player who shot the beam
            owner = tankID;
        }
    }
}
