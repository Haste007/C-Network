Console.WriteLine("Client(1) or Server(2) ?");
char c = '\0';

while (!int.TryParse(c.ToString(), out int choice))
{
    var key = Console.ReadKey();
    c = key.KeyChar;
}

TcpConn conn = new();
System.Console.WriteLine("\n");
switch (c)
{
    case '1':
        while (true)
        {

            System.Console.WriteLine("Enter Valid IP:");
            string? IP = Console.ReadLine();
            try
            {
                await conn.CreateClient(IP!);
            }
            catch (Exception)
            {
                Console.Clear();
                Console.WriteLine("Invalid IP!");
                continue;
            }
            break;
        }
        break;

    case '2':
        await conn.CreateServer();
        break;
    default:
        await conn.CreateServer();
        break;
}
