using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horse_Racing
{
    static class ACSII
    {
       static public void ACSIIWin()
       {
            Console.SetCursorPosition(20, 8);
            Console.WriteLine(" █████ █████                        █████   ███   █████  ███             ");
            Console.SetCursorPosition(20, 9);
            Console.WriteLine("▒▒███ ▒▒███                        ▒▒███   ▒███  ▒▒███  ▒▒▒              ");
            Console.SetCursorPosition(20, 10);
            Console.WriteLine(" ▒▒███ ███    ██████  █████ ████    ▒███   ▒███   ▒███  ████  ████████   ");
            Console.SetCursorPosition(20, 11);
            Console.WriteLine("  ▒▒█████    ███▒▒███▒▒███ ▒███     ▒███   ▒███   ▒███ ▒▒███ ▒▒███▒▒███  ");
            Console.SetCursorPosition(20, 12);
            Console.WriteLine("   ▒▒███    ▒███ ▒███ ▒███ ▒███     ▒▒███  █████  ███   ▒███  ▒███ ▒███  ");
            Console.SetCursorPosition(20, 13);
            Console.WriteLine("    ▒███    ▒███ ▒███ ▒███ ▒███      ▒▒▒█████▒█████▒    ▒███  ▒███ ▒███  ");
            Console.SetCursorPosition(20, 14);
            Console.WriteLine("    █████   ▒▒██████  ▒▒████████       ▒▒███ ▒▒███      █████ ████ █████ ");
            Console.SetCursorPosition(20, 15);
            Console.WriteLine("   ▒▒▒▒▒     ▒▒▒▒▒▒    ▒▒▒▒▒▒▒▒         ▒▒▒   ▒▒▒      ▒▒▒▒▒ ▒▒▒▒ ▒▒▒▒▒  ");
       }
        static public void ACSIILose()
        {
            Console.SetCursorPosition(20, 8);
            Console.WriteLine(" █████ █████                        █████                                ");
            Console.SetCursorPosition(20, 9);
            Console.WriteLine("▒▒███ ▒▒███                        ▒▒███                                 ");
            Console.SetCursorPosition(20, 10);
            Console.WriteLine(" ▒▒███ ███    ██████  █████ ████    ▒███         ██████   █████   ██████ ");
            Console.SetCursorPosition(20, 11);
            Console.WriteLine("  ▒▒█████    ███▒▒███▒▒███ ▒███     ▒███        ███▒▒███ ███▒▒   ███▒▒███");
            Console.SetCursorPosition(20, 12);
            Console.WriteLine("   ▒▒███    ▒███ ▒███ ▒███ ▒███     ▒███       ▒███ ▒███▒▒█████ ▒███████ ");
            Console.SetCursorPosition(20, 13);
            Console.WriteLine("    ▒███    ▒███ ▒███ ▒███ ▒███     ▒███      █▒███ ▒███ ▒▒▒▒███▒███▒▒▒  ");
            Console.SetCursorPosition(20, 14);
            Console.WriteLine("    █████   ▒▒██████  ▒▒████████    ███████████▒▒██████  ██████ ▒▒██████ ");
            Console.SetCursorPosition(20, 15);
            Console.WriteLine("   ▒▒▒▒▒     ▒▒▒▒▒▒    ▒▒▒▒▒▒▒▒    ▒▒▒▒▒▒▒▒▒▒▒  ▒▒▒▒▒▒  ▒▒▒▒▒▒   ▒▒▒▒▒▒  ");
        }
    }
}
