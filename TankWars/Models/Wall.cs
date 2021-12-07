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

        // Return whether the wall is vertical or horizonal
        public bool isVertical()
        {
            return p1.GetX() == p2.GetX();
        }

        public Vector2D GetWallVerticalBounds()
        {
            double boundry1 = 0;
            double boundry2 = 0;

            double y_coord1 = Point1.GetY(), y_coord2 = Point2.GetY();

            if (y_coord1 > y_coord2)
            {
                boundry1 = y_coord1 + 25;
                boundry2 = y_coord2 - 25;
            }

            else
            {
                boundry1 = y_coord2 + 25;
                boundry2 = y_coord1 - 25;
            }

            return new Vector2D(boundry1, boundry2);
        }

        public Vector2D GetWallHorizontalBounds()
        {
            double boundry1 = 0;
            double boundry2 = 0;

            // Horizontal Wall
            double x_coord1 = Point1.GetX(), x_coord2 = Point2.GetX();

            if (x_coord1 > x_coord2)
            {
                boundry1 = x_coord1 + 25;
                boundry2 = x_coord2 - 25;
            }

            else
            {
                boundry1 = x_coord2 + 25;
                boundry2 = x_coord1 - 25;
            }

            return new Vector2D(boundry1, boundry2);
        }
    }

    
}
