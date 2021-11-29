using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections;

namespace TankWars
{
    public class GameController
    {

        // The server update delegate and handler
        public delegate void ServerUpdateHandler();
        public event ServerUpdateHandler UpdateArrived;

        // Controller Handlers
        public delegate void ConnectedHandler();
        public event ConnectedHandler Connected;

        public delegate void ErrorHandler(string err);
        public event ErrorHandler Error;

        // The world container. Containing powerups, projectiles, and tanks.
        private World theWorld;

        // 900x900 pixels
        public int worldSize;
        public int playerID;

        // Record whether the moving keys are pressed or the mouse is clicked
        private bool movingPressed = false;
        private bool mousePressed = false;
        private string mostRecentlyPressed;
        private bool mouseMoved = false;

        //private Stack<string> movements;
        private HashSet<string> movements;

        // State representing the connection with the server
        SocketState theServer = null;

        public GameController()
        {
            theWorld = new World();
            //movements = new Stack<string>();
            movements = new HashSet<string>();
        }


        public World GetWorld()
        {
            return theWorld;
        }

        /// <summary>
        /// Begins the process of connecting to the server
        /// </summary>
        /// <param name="addr"></param>
        public void Connect(string addr)
        {
            Networking.ConnectToServer(OnConnect, addr, 11000);
        }


        /// <summary>
        /// Method to be invoked by the networking library when a connection is made
        /// </summary>
        /// <param name="state"></param>
        private void OnConnect(SocketState state)
        {
            if (state.ErrorOccurred)
            {
                // inform the view
                Error("Error connecting to server");
                return;
            }

            theServer = state;

            // inform the view
            Connected();

            // Start an event loop to receive messages from the server
            state.OnNetworkAction = ReceiveMessage;
            Networking.GetData(state);
        }

        /// <summary>
        /// Method to be invoked by the networking library when 
        /// data is available
        /// </summary>
        /// <param name="state"></param>
        private void ReceiveMessage(SocketState state)
        {
            if (state.ErrorOccurred)
            {
                // inform the view
                Error("Lost connection to server");
                return;
            }

            UpdateArrived();

            ProcessMessages(state);

            // Continue the event loop
            // state.OnNetworkAction has not been changed, 
            // so this same method (ReceiveMessage) 
            // will be invoked when more data arrives
            Networking.GetData(state);
        }

        private void ProcessMessages(SocketState state)
        {
            string totalData = state.GetData();
            string[] parts = Regex.Split(totalData, @"(?<=[\n])");

            lock(theWorld)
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

                    string pp = p.Substring(0, p.Length - 1);
                    string field = JsonField(pp);

                    if (field != "not_json")
                    {
                        switch (field)
                        {
                            case "tank":
                                Tank rebuilt_tank = JsonConvert.DeserializeObject<Tank>(pp);
                                theWorld.UpdateTank(rebuilt_tank.ID, rebuilt_tank);
                                break;
                            case "power":
                                Powerup rebuilt_pwr = JsonConvert.DeserializeObject<Powerup>(pp);
                                theWorld.UpdatePowerup(rebuilt_pwr.ID, rebuilt_pwr);
                                break;
                            case "proj":
                                Projectile rebuilt_proj = JsonConvert.DeserializeObject<Projectile>(pp);
                                theWorld.UpdateProjectile(rebuilt_proj.ID, rebuilt_proj);
                                break;
                            case "wall":
                                Wall rebuilt_wall = JsonConvert.DeserializeObject<Wall>(pp);
                                theWorld.AddWall(rebuilt_wall.ID, rebuilt_wall);
                                break;
                            case "startup data":
                                break;
                        }

                    }// end if

                    state.RemoveData(0, p.Length);
                }
            }

            // For whatever user inputs happened during the last frame,
            // process them.
            ProcessInputs();
        }

        /// <summary>
        /// Parses a given JSON to determine the type
        /// of the JSON object.
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        private string JsonField(string p)
        {
            // Check if input is not a JSON
            if (!p.Contains("{"))
            {
                if (p.Length < 3)
                {
                    Int32.TryParse(p, out int ID);
                    playerID = ID;
                    theWorld.ID = ID;
                }
                else
                {
                    Int32.TryParse(p, out int size);
                    worldSize = size;
                    theWorld.Size = size;
                }
                return "startup data";
            }

            JObject obj = JObject.Parse(p);

            JToken token = obj["tank"];
            if (token != null)
                return "tank";

            JToken token_1 = obj["power"];
            if (token_1 != null)
                return "power";

            JToken token_2 = obj["proj"];
            if (token_2 != null)
                return "proj";

            JToken token_3 = obj["wall"];
            if (token_3 != null)
                return "wall";

            // Checking for Player ID and world size at the
            // beginning of the server-reported JSON
            
            return "not_json";
        }

        /// <summary>
        /// Checks which inputs are currently held down
        /// Normally this would send a message to the server
        /// </summary>
        private void ProcessInputs()
        {
            if (movingPressed)
            {
                Controls move = new Controls(mostRecentlyPressed, "none", theWorld.ClientTank.TurretDirection);
                SendToServer(JsonConvert.SerializeObject(move));
            }


            //    if (movingPressed)
            //{
            //    //SendToServer(movements.Peek());

            //    Controls move = new Controls(movements.Peek(), "none", theWorld.ClientTank.TurretDirection);
            //    SendToServer(JsonConvert.SerializeObject(move));
            //}

            if (mousePressed)
                Console.WriteLine("mouse pressed");
        }

        /// <summary>
        /// Handling movement request
        /// </summary>
        public void HandleMoveRequest(string direction)
        {
            // {"moving":"up","fire":"main","tdir":{"x":1,"y":0}}
            movingPressed = true;
            mostRecentlyPressed = direction;

            movements.Add(direction);



            //movingPressed = true;
            //if (!movements.Contains(direction))
            //{
            //    //Controls move = new Controls(direction, "none", theWorld.ClientTank.TurretDirection);
            //    //movements.Push(JsonConvert.SerializeObject(move));

            //    movements.Push(direction);
            //}
        }

        /// <summary>
        /// Canceling a movement request
        /// </summary>
        public void CancelMoveRequest(string direction)
        {
            movements.Remove(direction);
            if (movements.Count == 0)
            {
                movingPressed = false;
                mostRecentlyPressed = "none";
                Controls move = new Controls(mostRecentlyPressed, "none", theWorld.ClientTank.TurretDirection);
                SendToServer(JsonConvert.SerializeObject(move));
            }



            //movements.Pop();
            //if (movements.Count == 0)
            //{
            //    movingPressed = false;
            //    Controls move = new Controls("none", "none", theWorld.ClientTank.TurretDirection);
            //    SendToServer(JsonConvert.SerializeObject(move));
            //}
        }

        public void HandleMouseMovement(Vector2D location)
        {
            theWorld.ClientTank.TurretDirection = location;
        }

        /// <summary>
        /// Handling mouse request
        /// </summary>
        public void HandleMouseRequest(/* pass info about which button here */)
        {
            mousePressed = true;
        }

        /// <summary>
        /// Canceling mouse request
        /// </summary>
        public void CancelMouseRequest(/* pass info about which button here */)
        {
            mousePressed = false;
        }

        /// <summary>
        /// Closes the connection with the server
        /// </summary>
        public void Close()
        {
            theServer?.TheSocket.Close();
        }

        /// <summary>
        /// Send a message to the server
        /// </summary>
        /// <param name="message"></param>
        public void SendToServer(string message)
        {
            if (theServer != null)
                Networking.Send(theServer.TheSocket, message + "\n");
        }
    }
}