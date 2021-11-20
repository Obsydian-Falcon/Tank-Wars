using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using TankWars;

namespace Models
{
    // {"proj":5,"loc":{"x":-279.01316584757348,"y":-226.5850218601696},"dir":{"x":-0.99983624342305211,"y":0.018096583591367461},
    // "died":false,"owner":0}

    [JsonObject(MemberSerialization.OptIn)]
    public class Projectile
    {
        // "0"
        [JsonProperty(PropertyName = "proj")]
        private int proj;
        // {"x":-144.24487352371216,"y":264.43469524383545}
        [JsonProperty(PropertyName = "loc")]
        private Vector2D loc;
        // {"x":0.45973361932084461,"y":-0.88805686713529608}
        [JsonProperty(PropertyName = "dir")]
        private Vector2D dir;
        // false
        [JsonProperty(PropertyName = "died")]
        private bool died;
        // "3"
        [JsonProperty(PropertyName = "owner")]
        private int owner;

        public Projectile(int projectileID, Vector2D location, Vector2D direction, bool hasDied, int ownerID)
        {
            // Unique projectile ID
            proj = projectileID;
            // Vector representing location
            loc = location;
            // Vector representing orientation
            dir = direction;
            // If projectile has hit something or left world bounds
            died = hasDied;
            // Tank ID of player who shot the projectile
            owner = ownerID;
        }

        public Vector2D GetLocation()
        {
            return loc;
        }
        public Vector2D GetOrientation()
        {
            return dir;
        }
        public int GetID()
        {
            return proj;
        }
    }
}
