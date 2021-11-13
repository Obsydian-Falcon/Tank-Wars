// Author: Camron Wilson, Walker Dauphin, November 2021
// NetworkController library

using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace NetworkUtil
{
    /// <summary>
    /// Control that abstracts the intricacies of server/client connections
    /// </summary>
    public static class Networking
    {
        private static bool socketException = false;
        /////////////////////////////////////////////////////////////////////////////////////////
        // Server-Side Code
        /////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Starts a TcpListener on the specified port and starts an event-loop to accept new clients.
        /// The event-loop is started with BeginAcceptSocket and uses AcceptNewClient as the callback.
        /// AcceptNewClient will continue the event-loop.
        /// </summary>
        /// <param name="toCall">The method to call when a new connection is made</param>
        /// <param name="port">The the port to listen on</param>
        public static TcpListener StartServer(Action<SocketState> toCall, int port)
        {
            try
            {
                // Setup and start a new TCP listener
                TcpListener listener = new TcpListener(IPAddress.Any, port);
                listener.Start();

                // Create a tuple to hold the listener and the connect delegate
                Tuple<TcpListener, Action<SocketState>> data =
                    new Tuple<TcpListener, Action<SocketState>>(listener, toCall);

                // Begin the client accept event loop
                listener.BeginAcceptSocket(AcceptNewClient, data);

                return listener;
            }
            catch
            {
                ReturnError(toCall, null, "There was a problem starting the connection");
                return null;


                //SocketState state = new SocketState(toCall, null);

                //state.ErrorMessage = "There was a problem starting the connection";
                //state.ErrorOccurred = true;
                //state.OnNetworkAction(state);
                //return null;
            }
        }

        /// <summary>
        /// To be used as the callback for accepting a new client that was initiated by StartServer, and 
        /// continues an event-loop to accept additional clients.
        ///
        /// Uses EndAcceptSocket to finalize the connection and create a new SocketState. The SocketState's
        /// OnNetworkAction should be set to the delegate that was passed to StartServer.
        /// Then invokes the OnNetworkAction delegate with the new SocketState so the user can take action. 
        /// 
        /// If anything goes wrong during the connection process (such as the server being stopped externally), 
        /// the OnNetworkAction delegate should be invoked with a new SocketState with its ErrorOccurred flag set to true 
        /// and an appropriate message placed in its ErrorMessage field. The event-loop should not continue if
        /// an error occurs.
        ///
        /// If an error does not occur, after invoking OnNetworkAction with the new SocketState, an event-loop to accept 
        /// new clients should be continued by calling BeginAcceptSocket again with this method as the callback.
        /// </summary>
        /// <param name="ar">The object asynchronously passed via BeginAcceptSocket. It must contain a tuple with 
        /// 1) a delegate so the user can take action (a SocketState Action), and 2) the TcpListener</param>
        private static void AcceptNewClient(IAsyncResult ar)
        {
            // Get Socket Action delegate and TcpListener from AsyncResult
            TcpListener listener = ((Tuple<TcpListener, Action<SocketState>>)ar.AsyncState).Item1;
            Action<SocketState> toCall = ((Tuple<TcpListener, Action<SocketState>>)ar.AsyncState).Item2;

            // Create a tuple to hold the connect delegate and the listener
            Tuple<TcpListener, Action<SocketState>> data =
                new Tuple<TcpListener, Action<SocketState>>(listener, toCall);

            SocketState state = null;
            try
            {
                // Finalize connection
                Socket newClient = listener.EndAcceptSocket(ar);

                // Create SocketState
                state = new SocketState(toCall, newClient);

                // Invoke OnNetworkAction delegate with SocketState
                state.OnNetworkAction(state);

            }
            catch (Exception)
            {
                ReturnError(toCall, null, "The new client could not be accepted");



                //// Create a socket state to hold an error flag and message
                //state = new SocketState(toCall, null);

                //// Set an appropriate message and set the error flag to true
                //state.ErrorMessage = "The new client has thrown an error";
                //state.ErrorOccurred = true;
                //state.OnNetworkAction(state);
            }

            try
            {
                // Call BeginAcceptSocket to restart event loop
                listener.BeginAcceptSocket(AcceptNewClient, data);
            }
            catch (Exception)
            {
                ReturnError(toCall, null, "The listener has thrown an error");


                //// Create a socket state to hold an error flag and message
                //state = new SocketState(toCall, null);

                //// Set an appropriate message and set the error flag to true
                //state.ErrorMessage = "The listener has thrown an error";
                //state.ErrorOccurred = true;
                //state.OnNetworkAction(state);
            }
        }

        /// <summary>
        /// Stops the given TcpListener.
        /// </summary>
        public static void StopServer(TcpListener listener)
        {
            try { listener.Stop(); }
            catch {  }
        }

        /////////////////////////////////////////////////////////////////////////////////////////
        // Client-Side Code
        /////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Begins the asynchronous process of connecting to a server via BeginConnect, 
        /// and using ConnectedCallback as the method to finalize the connection once it's made.
        /// 
        /// If anything goes wrong during the connection process, toCall should be invoked 
        /// with a new SocketState with its ErrorOccurred flag set to true and an appropriate message 
        /// placed in its ErrorMessage field. Depending on when the error occurs, this should happen either
        /// in this method or in ConnectedCallback.
        ///
        /// This connection process should timeout and produce an error (as discussed above) 
        /// if a connection can't be established within 3 seconds of starting BeginConnect.
        /// 
        /// </summary>
        /// <param name="toCall">The action to take once the connection is open or an error occurs</param>
        /// <param name="hostName">The server to connect to</param>
        /// <param name="port">The port on which the server is listening</param>
        public static void ConnectToServer(Action<SocketState> toCall, string hostName, int port)
        {
            // Establish the remote endpoint for the socket.
            IPHostEntry ipHostInfo;
            IPAddress ipAddress = IPAddress.None;

            // Determine if the server address is a URL or an IP
            try
            {
                ipHostInfo = Dns.GetHostEntry(hostName);
                bool foundIPV4 = false;
                foreach (IPAddress addr in ipHostInfo.AddressList)
                    if (addr.AddressFamily != AddressFamily.InterNetworkV6)
                    {
                        foundIPV4 = true;
                        ipAddress = addr;
                        break;
                    }
                // Didn't find any IPV4 addresses
                if (!foundIPV4)
                {
                    ReturnError(toCall, null, "Couldn't find IPV4 address");



                    //// Create a socket state to hold an error flag and message
                    //SocketState errorSocket = new SocketState(toCall, null);

                    //// Set an appropriate message and set the error flag to true
                    //errorSocket.ErrorMessage = "Couldn't find IPV4 address";
                    //errorSocket.ErrorOccurred = true;
                    //toCall(errorSocket);
                }
            }
            catch (Exception)
            {
                try
                {
                    // Check if host name is a valid IPaddress
                    ipAddress = IPAddress.Parse(hostName);
                }
                catch (Exception)
                {
                    ReturnError(toCall, null, "Not a valid address");



                    //// Create a socket state to hold an error flag and message
                    //SocketState errorSocket = new SocketState(toCall, null);

                    //// Set an appropriate message and set the error flag to true
                    //errorSocket.ErrorMessage = "Not a valid address";
                    //errorSocket.ErrorOccurred = true;
                    //toCall(errorSocket);
                }
            }

            // Create a TCP/IP socket.
            Socket socket = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);

            // This disables Nagle's algorithm (google if curious!)
            // Nagle's algorithm can cause problems for a latency-sensitive 
            // game like ours will be 
            socket.NoDelay = true;

            // Create a new SocketState and initialize the async result
            SocketState state = new SocketState(toCall, socket);
            IAsyncResult result = null;

            try
            {
                // Attempt to start the connection process
                result = state.TheSocket.BeginConnect(ipAddress, port, ConnectedCallback, state);
            }
            catch (Exception)
            {
                ReturnError(state.OnNetworkAction, state.TheSocket, "Connection failed");



                //// Set an appropriate message and set the error flag to true
                //state.ErrorMessage = "Connection failed";
                //state.ErrorOccurred = true;
                //state.OnNetworkAction(state);
            }

            // flag is false if 3 secs have passed since the connection started (connection timed out)
            bool success = result.AsyncWaitHandle.WaitOne(3000, true);

            if (!success)
            {
                // The connection timed out
                ReturnError(state.OnNetworkAction, state.TheSocket,
                    "The connection has timed out");



                //// The connection timed out
                //state.ErrorMessage = "Connection timed out";
                //state.ErrorOccurred = true;
                //state.OnNetworkAction(state);
            }
        }

        /// <summary>
        /// To be used as the callback for finalizing a connection process that was initiated by ConnectToServer.
        ///
        /// Uses EndConnect to finalize the connection.
        /// 
        /// As stated in the ConnectToServer documentation, if an error occurs during the connection process,
        /// either this method or ConnectToServer should indicate the error appropriately.
        /// 
        /// If a connection is successfully established, invokes the toCall Action that was provided to ConnectToServer (above)
        /// with a new SocketState representing the new connection.
        /// 
        /// </summary>
        /// <param name="ar">The object asynchronously passed via BeginConnect</param>
        private static void ConnectedCallback(IAsyncResult ar)
        {
            // Get the socket state from the async result
            SocketState state = (SocketState)ar.AsyncState;

            try
            {
                // Finalize connection
                state.TheSocket.EndConnect(ar);

                // Connection Successful
                // Invoke toCall Action using our current SocketState (errors and all)
                state.OnNetworkAction((SocketState)ar.AsyncState);
            }
            catch (Exception)
            {
                ReturnError(state.OnNetworkAction, state.TheSocket,
                    "An error has occured while connecting");
            }


            //try
            //{
            //    // Finalize connection
            //    ((SocketState)ar.AsyncState).TheSocket.EndConnect(ar);

            //    // Connection Successful
            //    // Invoke toCall Action using our current SocketState (errors and all)
            //    ((SocketState)ar.AsyncState).OnNetworkAction((SocketState)ar.AsyncState);
            //}
            //catch (Exception)
            //{
            //    // Create a socket state to hold an error flag and message
            //    SocketState failedState = (SocketState)ar.AsyncState;

            //    // Set an appropriate message and set the error flag to true
            //    failedState.ErrorMessage = "The callback was not successful";
            //    failedState.ErrorOccurred = true;
            //    failedState.OnNetworkAction(failedState);
            //}
           
        }


        /////////////////////////////////////////////////////////////////////////////////////////
        // Server and Client Common Code
        /////////////////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Begins the asynchronous process of receiving data via BeginReceive, using ReceiveCallback 
        /// as the callback to finalize the receive and store data once it has arrived.
        /// The object passed to ReceiveCallback via the AsyncResult should be the SocketState.
        /// 
        /// If anything goes wrong during the receive process, the SocketState's ErrorOccurred flag should 
        /// be set to true, and an appropriate message placed in ErrorMessage, then the SocketState's
        /// OnNetworkAction should be invoked. Depending on when the error occurs, this should happen either
        /// in this method or in ReceiveCallback.
        /// </summary>
        /// <param name="state">The SocketState to begin receiving</param>
        public static void GetData(SocketState state)
        {
            try
            {
                // Receive data
                state.TheSocket.BeginReceive(state.buffer, 0, state.buffer.Length, 
                    SocketFlags.None, ReceiveCallback, state);
            }
            catch (Exception)
            {
                ReturnError(state.OnNetworkAction, state.TheSocket,
                    "An error has occured while receiving the targeted data");



                //// Update error state and create a message
                //state.ErrorOccurred = true;
                //state.ErrorMessage = "An error has occured while receiving the targeted data";
                
                //// Invoke network Action
                //state.OnNetworkAction(state);
            }
        }

        /// <summary>
        /// To be used as the callback for finalizing a receive operation that was initiated by GetData.
        /// 
        /// Uses EndReceive to finalize the receive.
        ///
        /// As stated in the GetData documentation, if an error occurs during the receive process,
        /// either this method or GetData should indicate the error appropriately.
        /// 
        /// If data is successfully received:
        ///  (1) Read the characters as UTF8 and put them in the SocketState's unprocessed data buffer (its string builder).
        ///      This must be done in a thread-safe manner with respect to the SocketState methods that access or modify its 
        ///      string builder.
        ///  (2) Call the saved delegate (OnNetworkAction) allowing the user to deal with this data.
        /// </summary>
        /// <param name="ar"> 
        /// This contains the SocketState that is stored with the callback when the initial BeginReceive is called.
        /// </param>
        private static void ReceiveCallback(IAsyncResult ar)
        {
            // Get the socket state from the async result
            SocketState state = (SocketState)ar.AsyncState;

            try
            {
                // Finalizing the reception
                int numBytes = state.TheSocket.EndReceive(ar);

                // Reading the characters using the UTF8 protocol and adding them to the socket's stringBuilder
                string data = Encoding.UTF8.GetString(state.buffer, 0, numBytes);
                state.data.Append(data);

                // Invoke the toCall
                state.OnNetworkAction(state);
            }
            catch (Exception)
            {
                ReturnError(state.OnNetworkAction, state.TheSocket, 
                    "An error has occured while reading the targeted data");
            }



            //try
            //{
            //    //Finalizing the reception
            //    int numBytes = ((SocketState)ar.AsyncState).TheSocket.EndReceive(ar);

            //    //Reading the characters using the UTF8 protocol and adding them to the socket's stringBuilder
            //    string data = Encoding.UTF8.GetString(((SocketState)ar.AsyncState).buffer, 0, numBytes);
            //    ((SocketState)ar.AsyncState).data.Append(data);

            //    ((SocketState)ar.AsyncState).OnNetworkAction(((SocketState)ar.AsyncState));
            //}
            //catch (Exception)
            //{
            //    //ReturnError(((SocketState)ar.AsyncState).OnNetworkAction,
            //        //((SocketState)ar.AsyncState).TheSocket,
            //        //"An error has occured while reading the targeted data");

            //    ((SocketState)ar.AsyncState).ErrorOccurred = true;
            //    ((SocketState)ar.AsyncState).ErrorMessage = "An error has occured while reading the targeted data";

            //    ((SocketState)ar.AsyncState).OnNetworkAction(((SocketState)ar.AsyncState));
            //}
            
        }

        /// <summary>
        /// Begin the asynchronous process of sending data via BeginSend, using SendCallback to finalize the send process.
        /// 
        /// If the socket is closed, does not attempt to send.
        /// 
        /// If a send fails for any reason, this method ensures that the Socket is closed before returning.
        /// </summary>
        /// <param name="socket">The socket on which to send the data</param>
        /// <param name="data">The string to send</param>
        /// <returns>True if the send process was started, false if an error occurs or the socket is already closed</returns>
        public static bool Send(Socket socket, string data)
        {
            // Check if the socket has disconnected
            if (!socket.Connected)
                return false;

            try
            {
                // Put the data in a byte array
                byte[] writeArray = Encoding.UTF8.GetBytes(data);
                // Begin the send process using SendCallback
                socket.BeginSend(writeArray, 0, writeArray.Length, SocketFlags.None, SendCallback, socket);

                // Check if SendCallback threw
                if (socketException)
                {
                    socketException = false;
                    return false;
                }
                else
                    return true;
            }
            catch (Exception)
            {
                // Error occured, return false
                return false;
            }
        }

        /// <summary>
        /// To be used as the callback for finalizing a send operation that was initiated by Send.
        ///
        /// Uses EndSend to finalize the send.
        /// 
        /// This method must not throw, even if an error occurred during the Send operation.
        /// </summary>
        /// <param name="ar">
        /// This is the Socket (not SocketState) that is stored with the callback when
        /// the initial BeginSend is called.
        /// </param>
        private static void SendCallback(IAsyncResult ar)
        {
            try
            {
                //The socket stored within the callback
                Socket sendSocket = ((Socket)ar.AsyncState);

                //Finalizing the send
                sendSocket.EndSend(ar);
            }
            catch (Exception)
            {
                socketException = true;
            }
        }


        /// <summary>
        /// Begin the asynchronous process of sending data via BeginSend, using SendAndCloseCallback to finalize the send process.
        /// This variant closes the socket in the callback once complete. This is useful for HTTP servers.
        /// 
        /// If the socket is closed, does not attempt to send.
        /// 
        /// If a send fails for any reason, this method ensures that the Socket is closed before returning.
        /// </summary>
        /// <param name="socket">The socket on which to send the data</param>
        /// <param name="data">The string to send</param>
        /// <returns>True if the send process was started, false if an error occurs or the socket is already closed</returns>
        public static bool SendAndClose(Socket socket, string data)
        {
            if (!socket.Connected)
                return false;

            try
            {
                byte[] writeArray = Encoding.UTF8.GetBytes(data);
                socket.BeginSend(writeArray, 0, writeArray.Length, SocketFlags.None, SendAndCloseCallback, socket);
                return true;
            }
            catch (Exception)
            {
                socket.Close();
                return false;
            }
        }

        /// <summary>
        /// To be used as the callback for finalizing a send operation that was initiated by SendAndClose.
        ///
        /// Uses EndSend to finalize the send, then closes the socket.
        /// 
        /// This method must not throw, even if an error occurred during the Send operation.
        /// 
        /// This method ensures that the socket is closed before returning.
        /// </summary>
        /// <param name="ar">
        /// This is the Socket (not SocketState) that is stored with the callback when
        /// the initial BeginSend is called.
        /// </param>
        private static void SendAndCloseCallback(IAsyncResult ar)
        {
            //The socket stored within the callback
            Socket sendSocket = ((Socket)ar.AsyncState);
            try
            {
                //Finalizing the send
                sendSocket.EndSend(ar);
            }
            finally
            {
                sendSocket.Close();
            }
        }

        private static void ReturnError(Action<SocketState> toCall, Socket socket, string message)
        {
            // Create a socket state to hold an error flag and message
            SocketState errorSocket = new SocketState(toCall, socket);

            // Set an appropriate message and set the error flag to true
            errorSocket.ErrorMessage = message;
            errorSocket.ErrorOccurred = true;
            toCall(errorSocket);
        }
    }
}
