using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

string? input = null;
do
{   
System.Console.WriteLine("Enter your Name:");
input = Console.ReadLine();
}while(string.IsNullOrEmpty(input));
string name = input;


await UdpBroadcastService.Start(name);

