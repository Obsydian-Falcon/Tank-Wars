using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using TankWars;

namespace Models
{
    //{"tank":0,"loc":{"x":220.995264,"y":-235.63331367},"bdir":{"x":1.0,"y":0.0},
    //"tdir":{"x":-0.795849908004867,"y":0.60549395036502607},
    //"name":"Danny","hp":3,"score":0,"died":false,"dc":false,"join":false}

    [JsonObject(MemberSerialization.OptIn)]
    public class Tank
    {
        // "0"
        [JsonProperty(PropertyName = "tank")]
        private int tank;
        // "player"
        [JsonProperty(PropertyName = "name")]
        private string name;
        // "x":486.0684871673584,"y":54.912471771240234
        [JsonProperty(PropertyName = "loc")]
        private Vector2D loc;
        // {"x":1.0,"y":0.0}
        [JsonProperty(PropertyName = "bdir")]
        private Vector2D bdir;
        // {"x":-0.795849908004867,"y":0.60549395036502607}
        [JsonProperty(PropertyName = "tdir")]
        private Vector2D tdir;
        // "200"
        [JsonProperty(PropertyName = "score")]
        private int score;
        // 2 : (0-3)
        [JsonProperty(PropertyName = "hp")]
        private int hp;
        // false
        [JsonProperty(PropertyName = "died")]
        private bool died;
        // false
        [JsonProperty(PropertyName = "dc")]
        private bool dc;
        // false
        [JsonProperty(PropertyName = "join")]
        private bool join;

        // "Red"
        private string color;

        /// <summary></summary>
        /// <param name="scoreID">Integer by 100s</param>
        /// <param name="healthPoints">Integers: 0, 1, 2, 3</param>
        public Tank(int tankID, string nameID, Vector2D location, Vector2D bodyDirection, Vector2D turretDirection, 
            int scoreID, int healthPoints, bool hasDied, bool hasDisconnected, bool hasJoined, string tankColor)
        {
            // Unique tank ID
            tank = tankID;
            // Name of the player
            name = nameID;
            // Vector representing location
            loc = location;
            // Vector representing orientation of body
            bdir = bodyDirection;
            // Vector representing orientation of turret
            tdir = turretDirection;
            // Score of the player
            score = scoreID;
            // Health of the player
            hp = healthPoints;
            // If tank has died
            died = hasDied;
            // If tank has disconnected
            dc = hasDisconnected;
            // If tank has joined
            join = hasJoined;
            // The tank's color
            color = tankColor;
        }

        public string GetColor()
        {
            return color;
        }
        public Vector2D GetLocation()
        {
            return loc;
        }
        public Vector2D GetOrientation()
        {
            return bdir;
        }
        public int GetID()
        {
            return tank;
        }
        public string GetName()
        {
            return name;
        }
        public Vector2D GetTDirection()
        {
            return tdir;
        }
    }
}

