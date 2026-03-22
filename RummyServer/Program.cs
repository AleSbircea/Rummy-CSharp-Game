using System;
using System.Threading.Tasks;

namespace RummyServer
{
    class Program
    {
        //main-ul este static pentru a ști de unde să pornească execuția fără să creeze mai întâi un obiect
        static async Task Main(string[] args)
        {
            RummySession session = new RummySession(8888);
            await session.StartServer();
        }
    }
}