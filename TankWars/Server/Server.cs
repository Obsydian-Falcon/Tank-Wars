using System;
using NetworkUtil;
using Models;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Xml;
using TankWars;

namespace Server
{
    class Server
    {
        // Model of the world
        private static World theWorld;
        // Dictionary of connected clients
        private static Dictionary<long, SocketState> clients;
        private static HashSet<Wall> walls;
        private static Dictionary<int, Tank> tanks;
        private static int IDCounter;

        static void Main(string[] args)
        {
            // set everything up and start an event loop for accepting
            // connections, and start the frame loop (this one is not
            // an event loop, and is on its own thread).
            theWorld = new World();
            clients = new Dictionary<long, SocketState>();
            walls = new HashSet<Wall>();
            tanks = new Dictionary<int, Tank>();
            IDCounter = 0;
            // Read the XML and set appropriate model data
            Setup();

            Networking.StartServer(HandleNewClient, 11000);

            // Continue the main thread infinitely
            Console.Read();
        }

        /// <summary>
        /// Delegate to handle when a new client is connected to the server
        /// </summary>
        /// <param name="s"></param>
        private static void HandleNewClient(SocketState state)
        {
            // Seems too short?


            // Sets socketState's stored callback to be ReceiveName
            state.OnNetworkAction = ReceiveName;
            // Ask the client for data?
            Networking.GetData(state);
        }

        private static void ReceiveName(SocketState state)
        { 
            // Parse socket.GetData to find sent name, and create tank with that name
            // assign unique ID from socket.ID

            // Set the socketState's callback to handle client command requests

            // Send the startup info to the client

            // Add client's socket to the list of all clients / tanks

            // Then ask the client for more data (waiting for command requests)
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
            // Get the data from the socket and parse it
            string totalData = state.GetData();
            string[] parts = Regex.Split(totalData, @"(?<=[\n])");

            lock (theWorld)
            {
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
                    }
                    catch
                    {
                        // If a client sends a malformed request, disconnect that client.
                        clients.Remove(state.ID);
                        tanks.Remove(Convert.ToInt32(state.ID));
                        state.TheSocket.Disconnect(false);
                    }

                    state.RemoveData(0, p.Length);
                }
            }
        }

        private static void Setup()
        {
            // Read settings.xml, update all appropriate information in world model

            try
            {
                using (XmlReader reader = XmlReader.Create("..\\..\\..\\Resources\\settings.xml"))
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
                                    theWorld.UniverseSize = reader.ReadElementContentAsInt();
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
                                    // P1 header
                                    reader.Read();
                                    // X header
                                    reader.Read();
                                    // Assign P1 x-coord
                                    double p1_x = reader.ReadElementContentAsDouble();
                                    // Y header
                                    reader.Read();
                                    // Assign P1 y-coord
                                    double p1_y = reader.ReadElementContentAsDouble();
                                    // P2 header
                                    reader.Read();
                                    // X header
                                    reader.Read();
                                    // Assign P2 x-coord
                                    double p2_x = reader.ReadElementContentAsDouble();
                                    // Y header
                                    reader.Read();
                                    // Assign P2 y-coord
                                    double p2_y = reader.ReadElementContentAsDouble();
                                    // Create a new wall
                                    Vector2D p1 = new Vector2D(p1_x, p1_y);
                                    Vector2D p2 = new Vector2D(p2_x, p2_y);
                                    walls.Add(new Wall(IDCounter, p1, p2));
                                    IDCounter++;
                                    break;
                            }
                        }
                    }
                }
            }
            catch
            {
                
            }


        }

        private static void Update()
        {
            // Worker method for new thread
            // Update the world
            // Sends new world data to each client
        }
    }
}
