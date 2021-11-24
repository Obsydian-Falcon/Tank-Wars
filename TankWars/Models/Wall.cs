using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using TankWars;

namespace Models
{
    // {"wall":1,"p1":{"x":-575.0,"y":-575.0},"p2":{"x":-575.0,"y":575.0}}

    [JsonObject(MemberSerialization.OptIn)]
    public class Wall
    {
        // "0"
        [JsonProperty(PropertyName = "wall")]
        private int wall;
        // {"x":-575.0,"y":-575.0}
        [JsonProperty(PropertyName = "p1")]
        private Vector2D p1;
        // {"x":-575.0,"y":575.0}
        [JsonProperty(PropertyName = "p2")]
        private Vector2D p2;

        public Wall(int wallID, Vector2D point1, Vector2D point2)
        {
            // Unique wall ID
            wall = wallID;
            // Endpoint 1 location
            p1 = point1;
            // Endpoint 2 location
            p2 = point2;
        }

        // Wall properties
        public int ID { get { return wall; } set { wall = value; } }

        public Vector2D Point1 { get { return p1; } set { p1 = value; } }

        public Vector2D Point2 { get { return p2; } set { p2 = value; } }
    }
}
