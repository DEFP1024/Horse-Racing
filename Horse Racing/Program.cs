using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horse_Racing
{
    internal class Program
    {
        static void Start()
        {
            Player player = new Player();
        }

        static void Main(string[] args)
        {
            Console.SetBufferSize(500, 500);
            Console.SetWindowSize(500, 500);
            Console.OutputEncoding = Encoding.UTF8;
            UI.StartUI();
        }
    }
}
