using System;
using NetworkUtil;
using Models;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Xml;
using TankWars;
using System.Threading;
using System.Diagnostics;

namespace Server
{
    class ServerController
    {
        // Model of the world
        private static World theWorld;
        // Dictionary of connected clients
        
        private static int IDCounter;
        private static int safetyDistance;

        static void Main(string[] args)
        {
            // set everything up and start an event loop for accepting
            // connections, and start the frame loop (this one is not
            // an event loop, and is on its own thread).
            theWorld = new World();
            IDCounter = 0;
            safetyDistance = theWorld.WallSize / 2 + theWorld.TankSize / 2;
            // Read the XML and set appropriate model data
            Setup();

            Networking.StartServer(HandleNewClient, 11000);

            // Call update on a new thread
            Thread t1 = new Thread(FrameStaller);
            t1.Start();

            // Continue the main thread infinitely
            Console.WriteLine("Server is running. Now accepting clients.");
            Console.Read();
        }

        /// <summary>
        /// Delegate to handle when a new client is connected to the server
        /// </summary>
        /// <param name="s"></param>
        private static void HandleNewClient(SocketState state)
        {
            Console.WriteLine("Accepted new connection.");
            // Sets socketState's stored callback to be ReceiveName
            state.OnNetworkAction = ReceiveName;
            // Ask the client for data?
            Networking.GetData(state);
        }

        private static void ReceiveName(SocketState state)
        {
            if (state.ErrorOccurred)
            {
                return;
            }

            lock (theWorld)
            {
                // Parse socket.GetData to find sent name
                string data = state.GetData();
                // Remove the newline character
                string playerName = data.Substring(0, data.Length - 1);
                state.RemoveData(0, data.Length);

                // Create tank with that name and assign unique ID from socket.ID
                Tank newPlayer = new Tank(Convert.ToInt32(state.ID), playerName, RandomLocation(), new Vector2D(0, -1),
                    new Vector2D(0, -1), 0, theWorld.StartingHP, false, false, true);

                // Set the socketState's callback to handle client command requests
                state.OnNetworkAction = HandleClientRequests;

                // Send the startup info to the client
                // Player ID
                Networking.Send(state.TheSocket, newPlayer.ID + "\n");
                // World size
                Networking.Send(state.TheSocket, theWorld.Size + "\n");
                // Walls
                foreach (Wall w in theWorld.GetWalls())
                {
                    Networking.Send(state.TheSocket, JsonConvert.SerializeObject(w) + "\n");
                }

                // Add client's socket to the list of all clients / tanks
                theWorld.AddClient(state);
                theWorld.AddTank(newPlayer.ID, newPlayer);

                Console.WriteLine("Player(" + newPlayer.ID + ") \"" + newPlayer.Name + "\" joined.");
            }

            // Then ask the client for more data (waiting for command requests)
            Networking.GetData(state);
        }

        private static void HandleClientRequests(SocketState state)
        {
            if (state.ErrorOccurred)
            {
                return;
            }

            // Proccess those server messages
            ProcessMessages(state);

            // Continue the event loop
            Networking.GetData(state);
        }

        private static void ProcessMessages(SocketState state)
        {
            lock (theWorld)
            {
                // Get the data from the socket and parse it
                string totalData = state.GetData();
                string[] parts = Regex.Split(totalData, @"(?<=[\n])");

                // Looping over the data for JSON information
                foreach (string p in parts)
                {
                    // Ignore empty strings added by the regex splitter
                    if (p.Length == 0)
                        continue;
                    // Ensuring our regex splitter
                    if (p[p.Length - 1] != '\n')
                        break;

                    // Remove the newline character and deserialize into a control object
                    string pp = p.Substring(0, p.Length - 1);
                    try
                    {
                        Controls clientRequest = JsonConvert.DeserializeObject<Controls>(pp);
                        UpdateTankState(clientRequest, Convert.ToInt32(state.ID));
                        if(clientRequest.FireState == "main")
                        {
                            SpawnProjectile(Convert.ToInt32(state.ID));
                        }
                        if (clientRequest.FireState == "alt")
                        {
                            //UpdateBeams();
                        }
                    }
                    catch
                    {
                        // If a client sends a malformed request, disconnect that client.
                        theWorld.RemoveClient(state);
                        theWorld.RemoveTank(Convert.ToInt32(state.ID));
                        state.TheSocket.Disconnect(false);
                    }

                    state.RemoveData(0, p.Length);
                }
            }
        }

        private static void UpdateTankState(Controls playerInput, int ID)
        {
            string direction = playerInput.MovingDirection;
            Tank playerTank = theWorld.GetTank(ID);

            // Update the player's turret direction
            playerTank.TurretDirection = playerInput.AimDirection;

            // Check if move request puts tank into an illegal area and if they have not moved this frame
            if (!playerTank.HasMoved && SafeMovement(playerTank, ref direction))
            {
                Vector2D currLoc = playerTank.Location;
                Vector2D newLoc;
                switch (direction)
                {
                    case "up":
                        newLoc = new Vector2D(currLoc.GetX(), currLoc.GetY() - theWorld.EngineStrength);
                        playerTank.Location = newLoc;
                        playerTank.BodyDirection = new Vector2D(0, -1);
                        break;
                    case "down":
                        newLoc = new Vector2D(currLoc.GetX(), currLoc.GetY() + theWorld.EngineStrength);
                        playerTank.Location = newLoc;
                        playerTank.BodyDirection = new Vector2D(0, 1);
                        break;
                    case "left":
                        newLoc = new Vector2D(currLoc.GetX() - theWorld.EngineStrength, currLoc.GetY());
                        playerTank.Location = newLoc;
                        playerTank.BodyDirection = new Vector2D(-1, 0);
                        break;
                    case "right":
                        newLoc = new Vector2D(currLoc.GetX() + theWorld.EngineStrength, currLoc.GetY());
                        playerTank.Location = newLoc;
                        playerTank.BodyDirection = new Vector2D(1, 0);
                        break;
                }
                playerTank.HasMoved = true;
            }
        }

        /// <summary>
        /// Private helper to determine if a tank can safely move
        /// in the requested direction without collision
        /// </summary>
        /// <param name="playerTank"></param>
        /// <param name="direction"></param>
        /// <returns></returns>
        private static bool SafeMovement(Tank playerTank, ref string direction)
        {
            // If not moving, just return false
            if (direction == "none")
                return false;

            bool isSafe = true;
            double loc_x = playerTank.Location.GetX();
            double loc_y = playerTank.Location.GetY();

            // Check each wall section for potential movement collision
            foreach (Wall w in theWorld.GetWalls())
            {
                // If move request puts tank into an illegal area, deny move request
                switch (direction)
                {
                    case "up":
                        // Check if the wall is Vertical
                        if (w.isVertical())
                        {
                            if ((loc_y - 30) - theWorld.EngineStrength < w.GetWallVerticalBounds().GetX() &&
                                (loc_y - 30) - theWorld.EngineStrength > w.GetWallVerticalBounds().GetY() &&
                                (loc_x - 25) < w.GetWallHorizontalBounds().GetX() &&
                                (loc_x + 25) > w.GetWallHorizontalBounds().GetY())
                                isSafe = false;
                        }
                        // Check if the wall is Horizontal
                        else
                        {
                            // Retrieve the Boundaries of the walls and make sure the 
                            // tank is operating outside those bounds
                            if ((loc_x - 25) < w.GetWallHorizontalBounds().GetX() &&
                                (loc_x + 25) > w.GetWallHorizontalBounds().GetY() &&
                                (loc_y - 30) - theWorld.EngineStrength < w.GetWallVerticalBounds().GetX() &&
                                (loc_y - 30) - theWorld.EngineStrength > w.GetWallVerticalBounds().GetY())
                                isSafe = false;
                        }
                        break;
                    case "down":
                        // Check if the wall is Vertical
                        if (w.isVertical())
                        {
                            if ((loc_y + 30) + theWorld.EngineStrength < w.GetWallVerticalBounds().GetX() &&
                                (loc_y + 30) + theWorld.EngineStrength > w.GetWallVerticalBounds().GetY() &&
                                (loc_x - 25) < w.GetWallHorizontalBounds().GetX() &&
                                (loc_x + 25) > w.GetWallHorizontalBounds().GetY())
                                isSafe = false;
                        }
                        // Check if the wall is Horizontal
                        else
                        {
                            // Retrieve the Boundaries of the walls and make sure the 
                            // tank is operating outside those bounds
                            if ((loc_x - 25) < w.GetWallHorizontalBounds().GetX() &&
                                (loc_x + 25) > w.GetWallHorizontalBounds().GetY() &&
                                (loc_y + 30) + theWorld.EngineStrength < w.GetWallVerticalBounds().GetX() &&
                                (loc_y + 30) + theWorld.EngineStrength > w.GetWallVerticalBounds().GetY())
                                isSafe = false;
                        }
                        break;
                    case "left":
                        // Check if the wall is Vertical
                        if (w.isVertical())
                        {
                            if ((loc_y - 25) < w.GetWallVerticalBounds().GetX() &&
                                (loc_y + 25) > w.GetWallVerticalBounds().GetY() &&
                                (loc_x - 30) - theWorld.EngineStrength < w.GetWallHorizontalBounds().GetX() &&
                                (loc_x - 30) - theWorld.EngineStrength > w.GetWallHorizontalBounds().GetY())
                                isSafe = false;
                        }
                        // Check if the wall is Horizontal
                        else
                        {
                            // Retrieve the Boundaries of the walls and make sure the 
                            // tank is operating outside those bounds
                            if ((loc_x - 30) - theWorld.EngineStrength < w.GetWallHorizontalBounds().GetX() &&
                                (loc_x - 30) - theWorld.EngineStrength > w.GetWallHorizontalBounds().GetY() &&
                                (loc_y - 25) < w.GetWallVerticalBounds().GetX() &&
                                (loc_y + 25) > w.GetWallVerticalBounds().GetY())
                                isSafe = false;
                        }
                        break;
                    case "right":
                        // Check if the wall is Vertical
                        if (w.isVertical())
                        {
                            if ((loc_y - 25) < w.GetWallVerticalBounds().GetX() &&
                                (loc_y + 25) > w.GetWallVerticalBounds().GetY() &&
                                (loc_x + 30) + theWorld.EngineStrength < w.GetWallHorizontalBounds().GetX() &&
                                (loc_x + 30) + theWorld.EngineStrength > w.GetWallHorizontalBounds().GetY())
                                isSafe = false;
                        }
                        // Check if the wall is Horizontal
                        else
                        {
                            // Retrieve the Boundaries of the walls and make sure the 
                            // tank is operating outside those bounds
                            if ((loc_x + 30) + theWorld.EngineStrength < w.GetWallHorizontalBounds().GetX() &&
                                (loc_x + 30) + theWorld.EngineStrength > w.GetWallHorizontalBounds().GetY() &&
                                (loc_y - 25) < w.GetWallVerticalBounds().GetX() &&
                                (loc_y + 25) > w.GetWallVerticalBounds().GetY())
                                isSafe = false;
                        }
                        break;
                }
            }

            if (!isSafe)
                direction = "none";
            return isSafe;
        }

        private static bool IsIntersectingWithOther(Object obj1, Object obj2)
        {
            if (obj1 is Tank && obj2 is Wall)
            {
                Tank tank = (Tank)obj1;
                Wall wall = (Wall)obj2;

                Vector2D tankUpperLeft = new Vector2D(tank.Location.GetX() - 30, tank.Location.GetY() - 30);
                Vector2D tankBottomRight = new Vector2D(tank.Location.GetX() + 30, tank.Location.GetY() + 30);
                Vector2D wallUpperLeft = new Vector2D(wall.GetWallHorizontalBounds().GetY(), wall.GetWallVerticalBounds().GetX());
                Vector2D wallBottomRight = new Vector2D(wall.GetWallHorizontalBounds().GetX(), wall.GetWallVerticalBounds().GetY());
                
                return RectangleIntersects(tankUpperLeft, tankBottomRight, wallUpperLeft, wallBottomRight);
            }
            else if (obj1 is Projectile && obj2 is Wall)
            {
                Projectile proj = (Projectile)obj1;
                Wall wall = (Wall)obj2;

                Vector2D projUpperLeft = new Vector2D(proj.Location.GetX() - 15, proj.Location.GetY() - 15);
                Vector2D projBottomRight = new Vector2D(proj.Location.GetX() + 15, proj.Location.GetY() + 15);
                Vector2D wallUpperLeft = new Vector2D(wall.GetWallHorizontalBounds().GetY(), wall.GetWallVerticalBounds().GetX());
                Vector2D wallBottomRight = new Vector2D(wall.GetWallHorizontalBounds().GetX(), wall.GetWallVerticalBounds().GetY());

                return RectangleIntersects(projUpperLeft, projBottomRight, wallUpperLeft, wallBottomRight);
            }
            else if (obj1 is Projectile && obj2 is Tank)
            {
                Projectile proj = (Projectile)obj1;
                Tank tank = (Tank)obj2;

                Vector2D projUpperLeft = new Vector2D(proj.Location.GetX() - 15, proj.Location.GetY() - 15);
                Vector2D projBottomRight = new Vector2D(proj.Location.GetX() + 15, proj.Location.GetY() + 15);
                Vector2D tankUpperLeft = new Vector2D(tank.Location.GetX() - 30, tank.Location.GetY() - 30);
                Vector2D tankBottomRight = new Vector2D(tank.Location.GetX() + 30, tank.Location.GetY() + 30);

                return RectangleIntersects(projUpperLeft, projBottomRight, tankUpperLeft, tankBottomRight);
            }
            else if (obj1 is Beam && obj2 is Tank)
            {
                Beam beam = (Beam)obj1;
                Tank tank = (Tank)obj2;

                Intersects()
            }






            return false;
        }


        private static void SpawnProjectile(int ID)
        {
            // Get the owner of the projectile
            Tank playerTank = theWorld.GetTank(ID);
            // Create new projectile object
            Projectile proj = new Projectile(((List<Projectile>)theWorld.GetProjectiles()).Count, 
                playerTank.Location, playerTank.TurretDirection, false, ID);
            // Initialize velocity
            proj.Velocity *= theWorld.ProjectileSpeed;
        }


        private static void Setup()
        {
            // Read settings.xml, update all appropriate information in world model

            try
            {
                using (XmlReader reader = XmlReader.Create("..\\..\\..\\..\\Resources\\settings.xml"))
                {
                    // While there is another XML tag
                    while (reader.Read())
                    {
                        // If the next item is an XML tag
                        if (reader.IsStartElement())
                        {
                            // Read the name of the tag
                            switch (reader.Name.ToString())
                            {
                                case "UniverseSize":
                                    theWorld.Size = reader.ReadElementContentAsInt();
                                    break;
                                case "MSPerFrame":
                                    theWorld.MSPerFrame = reader.ReadElementContentAsInt();
                                    break;
                                case "FramesPerShot":
                                    theWorld.FramesPerShot = reader.ReadElementContentAsInt();
                                    break;
                                case "RespawnRate":
                                    theWorld.RespawnRate = reader.ReadElementContentAsInt();
                                    break;
                                case "StartingHP":
                                    theWorld.StartingHP = reader.ReadElementContentAsInt();
                                    break;
                                case "ProjectileSpeed":
                                    theWorld.ProjectileSpeed = reader.ReadElementContentAsInt();
                                    break;
                                case "EngineStrength":
                                    theWorld.EngineStrength = reader.ReadElementContentAsInt();
                                    break;
                                case "TankSize":
                                    theWorld.TankSize = reader.ReadElementContentAsInt();
                                    break;
                                case "WallSize":
                                    theWorld.WallSize = reader.ReadElementContentAsInt();
                                    break;
                                case "MaxPowerups":
                                    theWorld.MaxPowerups = reader.ReadElementContentAsInt();
                                    break;
                                case "MaxPowerupDelay":
                                    theWorld.MaxPowerupDelay = reader.ReadElementContentAsInt();
                                    break;
                                case "Wall":
                                    // Whitespace
                                    reader.Read();
                                    // P1 header
                                    reader.Read();
                                    // X header
                                    reader.Read();
                                    // Assign P1 x-coord
                                    double p1_x = reader.ReadElementContentAsDouble();
                                    // Assign P1 y-coord
                                    double p1_y = reader.ReadElementContentAsDouble();
                                    // Whitespace
                                    reader.Read();
                                    // P2 header
                                    reader.Read();
                                    // X header
                                    reader.Read();
                                    // Assign P2 x-coord
                                    double p2_x = reader.ReadElementContentAsDouble();
                                    // Assign P2 y-coord
                                    double p2_y = reader.ReadElementContentAsDouble();
                                    // Create a new wall
                                    Vector2D p1 = new Vector2D(p1_x, p1_y);
                                    Vector2D p2 = new Vector2D(p2_x, p2_y);
                                    theWorld.AddWall(IDCounter, new Wall(IDCounter, p1, p2));
                                    IDCounter++;
                                    break;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Something wrong with reading the settings file?
                Console.WriteLine("There was an error reading the settings.xml");
            }
        }


        /// <summary>
        /// Helper method to determine a valid, random spawn location
        /// </summary>
        /// <returns>Valid spawnpoint</returns>
        private static Vector2D RandomLocation()
        {
            // Find where the walls are, to avoid them
            // Keep player within world size boundaries
            bool isValid = false;
            Double loc_x = 0;
            Double loc_y = 0;

            // Loop until a valid spot is found
            while (!isValid)
            {
                // Create a random spot inside world border
                Random r = new Random();
                loc_x = r.NextDouble() * ((theWorld.Size / 2) - (-(theWorld.Size / 2))) + (-(theWorld.Size / 2));
                loc_y = r.NextDouble() * ((theWorld.Size / 2) - (-(theWorld.Size / 2))) + (-(theWorld.Size / 2));

                isValid = true;

                // Check each wall section for spawn point collision
                foreach (Wall w in theWorld.GetWalls())
                {
                    // If spawn point does not collide with wall
                    if ((loc_x > w.Point1.GetX() + safetyDistance || loc_x < w.Point1.GetX() - safetyDistance) && 
                        (loc_x > w.Point2.GetX() + safetyDistance || loc_x < w.Point2.GetX() - safetyDistance) &&
                        (loc_y > w.Point1.GetY() + safetyDistance || loc_y < w.Point1.GetY() - safetyDistance) && 
                        (loc_y > w.Point2.GetY() + safetyDistance || loc_y < w.Point2.GetY() - safetyDistance))
                    {
                        continue;
                    }
                    else
                        // Spawn point collides with a wall so invalidate and loop again
                        isValid = false;
                }
            }

            // Spawnpoint is valid, return
            return new Vector2D(loc_x, loc_y);
        }

        /// <summary>
        /// Determines if a ray interescts a circle
        /// </summary>
        /// <param name="rayOrig">The origin of the ray</param>
        /// <param name="rayDir">The direction of the ray</param>
        /// <param name="center">The center of the circle</param>
        /// <param name="r">The radius of the circle</param>
        /// <returns></returns>
        public static bool Intersects(Vector2D rayOrig, Vector2D rayDir, Vector2D center, double r)
        {
            // ray-circle intersection test
            // P: hit point
            // ray: P = O + tV
            // circle: (P-C)dot(P-C)-r^2 = 0
            // substituting to solve for t gives a quadratic equation:
            // a = VdotV
            // b = 2(O-C)dotV
            // c = (O-C)dot(O-C)-r^2
            // if the discriminant is negative, miss (no solution for P)
            // otherwise, if both roots are positive, hit

            double a = rayDir.Dot(rayDir);
            double b = ((rayOrig - center) * 2.0).Dot(rayDir);
            double c = (rayOrig - center).Dot(rayOrig - center) - r * r;

            // discriminant
            double disc = b * b - 4.0 * a * c;

            if (disc < 0.0)
                return false;

            // find the signs of the roots
            // technically we should also divide by 2a
            // but all we care about is the sign, not the magnitude
            double root1 = -b + Math.Sqrt(disc);
            double root2 = -b - Math.Sqrt(disc);

            return (root1 > 0.0 && root2 > 0.0);
        }

        /// <summary>
        /// Check if two rectangles are colliding
        /// </summary>
        /// <param name="upperLeft_1"></param>
        /// <param name="bottomRight_1"></param>
        /// <param name="upperLeft_2"></param>
        /// <param name="bottomRight_2"></param>
        /// <returns></returns>
        private static bool RectangleIntersects(Vector2D upperLeft_1, Vector2D bottomRight_1,
                          Vector2D upperLeft_2, Vector2D bottomRight_2)
        {
            // If one rectangle is on left side of other
            if (upperLeft_1.GetX() >= bottomRight_2.GetX() || upperLeft_2.GetX() >= bottomRight_1.GetX())
            {
                return false;
            }

            // If one rectangle is above other
            if (bottomRight_1.GetY() >= upperLeft_2.GetY() || bottomRight_2.GetY() >= upperLeft_1.GetY())
            {
                return false;
            }

            return true;
        }

        //private static void ProjectileCooldown()
        //{
        //    Stopwatch projWatch = new Stopwatch();
        //    projWatch.Start();



        //    // Stall for cooldown time
        //    while (projWatch.ElapsedMilliseconds < theWorld.FramesPerShot * theWorld.MSPerFrame) { }

        //    // Allow fire again
        //    lock(theWorld)
        //    {

        //    }
        //}

        private static void FrameStaller()
        {
            Stopwatch frameWatch = new Stopwatch();
            frameWatch.Start();

            while (true)
            {
                while (frameWatch.ElapsedMilliseconds < theWorld.MSPerFrame)
                {  }
                frameWatch.Restart();
                Update();
            }
        }

        private static void Update()
        {
            lock (theWorld)
            {
                // Worker method for new thread
                // Sends new world data to each client
                foreach (SocketState client in theWorld.GetClients())
                {
                    foreach (Tank tank in theWorld.GetTanks())
                    {
                        Networking.Send(client.TheSocket, JsonConvert.SerializeObject(tank) + "\n");
                        tank.HasMoved = false;
                    }

                    foreach (Projectile proj in theWorld.GetProjectiles())
                    {
                        // Add 1 velocity to the current location to move it
                        proj.Location += proj.Velocity;

                        // check for collisions with walls and tanks
                        //  if colliding with a tank, be sure to update that tank's health




                        Networking.Send(client.TheSocket, JsonConvert.SerializeObject(proj) + "\n");
                    }
                }

                
            }
            


            // Invoke every frame loop iteration

        }
    }
}
