using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace RummyServer
{
    public class RummySession
    {
        private List<TcpClient> players = new List<TcpClient>();
        private List<string> playerNames = new List<string>();
        private int port;
        public RummySession(int port)
        {
            this.port = port;
        }
        public async Task StartServer()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"=== SERVER ACTIVE ON PORT {port} ===");
            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                players.Add(client);
                _ = HandleClient(client);//pornește logica de comunicare pentru jucătorul nou intrat
            }
        }
        private async Task HandleClient(TcpClient client)
        {
            try
            {
                StreamReader reader = new StreamReader(client.GetStream());
                StreamWriter sw = new StreamWriter(client.GetStream()) { AutoFlush = true };
                string name = await reader.ReadLineAsync();
                if (string.IsNullOrEmpty(name)) return;

                lock (players)
                {
                    playerNames.Add(name);
                }
                int myIndex = players.IndexOf(client);
                await sw.WriteLineAsync($"YOUR_ID|{myIndex}");
                Console.WriteLine($"New player: {name} assigned ID: {myIndex}");
                await BroadcastPlayerList(); // actualizarea listei de jucători
                while (true)
                {
                    string msg = await reader.ReadLineAsync();
                    if (msg == null) break;
                    if (msg.StartsWith("START_GAME|")) 
                    {
                        await BroadcastMessage(msg, client, true); 
                    }
                    else 
                    { 
                        await BroadcastMessage(msg, client, false);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                lock (players)
                {
                    int idx = players.IndexOf(client);
                    if (idx != -1)
                    {
                        players.RemoveAt(idx);
                        playerNames.RemoveAt(idx);
                    }
                }
                await BroadcastPlayerList(); 
            }
        }

        private async Task BroadcastPlayerList()
        {
            string fullListMsg = "PLAYER_LIST";
            lock (players)
            {
                foreach (string n in playerNames)
                {
                    fullListMsg += "|" + n;
                }
            }

            await BroadcastMessage(fullListMsg, null);
        }

        private async Task BroadcastMessage(string message, TcpClient excludeClient, bool sendToAll = false)
        {
            TcpClient[] currentPlayers;
            lock (players) { currentPlayers = players.ToArray(); }

            foreach (var p in currentPlayers)
            {
                if ((sendToAll || p != excludeClient) && p.Connected)
                {
                    try
                    {
                        StreamWriter writer = new StreamWriter(p.GetStream()) { AutoFlush = true };
                        await writer.WriteLineAsync(message);
                    }
                    catch { }
                }
            }
        }
    }
}