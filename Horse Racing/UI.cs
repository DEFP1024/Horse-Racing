using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Services;
using System.Text;
using System.Threading.Tasks;

namespace Horse_Racing
{

    
    static class UI
    {

        static int _count = 1;
        static bool inputEnter = false;
        static public int InputKey(int maxCount)
        {
            inputEnter = false;

            while (true)
            {
                ConsoleKeyInfo _inputKey = Console.ReadKey(true);
             
                switch (_inputKey.Key)
                {
                    case ConsoleKey.UpArrow:
                        _count++;
                        if (maxCount < _count)
                        { _count = 1; }
                        return _count;
                    case ConsoleKey.DownArrow:
                        _count--;
                        if (1 > _count)
                        { _count = maxCount; }
                        return _count;
                    case ConsoleKey.Enter:
                        inputEnter = true;
                        return _count;
                }
            }
        }

        static public void StartUI()
        {
            string title = @"
┌────────────────────────────────────────────────────────────────────────────────────────────────────────────────┐
│ █████   █████                                        ███████████                       ███                     │
│▒▒███   ▒▒███                                        ▒▒███▒▒▒▒▒███                     ▒▒▒                      │
│ ▒███    ▒███   ██████  ████████   █████   ██████     ▒███    ▒███   ██████    ██████  ████  ████████    ███████│
│ ▒███████████  ███▒▒███▒▒███▒▒███ ███▒▒   ███▒▒███    ▒██████████   ▒▒▒▒▒███  ███▒▒███▒▒███ ▒▒███▒▒███  ███▒▒███│
│ ▒███▒▒▒▒▒███ ▒███ ▒███ ▒███ ▒▒▒ ▒▒█████ ▒███████     ▒███▒▒▒▒▒███   ███████ ▒███ ▒▒▒  ▒███  ▒███ ▒███ ▒███ ▒███│
│ ▒███    ▒███ ▒███ ▒███ ▒███      ▒▒▒▒███▒███▒▒▒      ▒███    ▒███  ███▒▒███ ▒███  ███ ▒███  ▒███ ▒███ ▒███ ▒███│
│ █████   █████▒▒██████  █████     ██████ ▒▒██████     █████   █████▒▒████████▒▒██████  █████ ████ █████▒▒███████│
│▒▒▒▒▒   ▒▒▒▒▒  ▒▒▒▒▒▒  ▒▒▒▒▒     ▒▒▒▒▒▒   ▒▒▒▒▒▒     ▒▒▒▒▒   ▒▒▒▒▒  ▒▒▒▒▒▒▒▒  ▒▒▒▒▒▒  ▒▒▒▒▒ ▒▒▒▒ ▒▒▒▒▒  ▒▒▒▒▒███│
│                                                                                                        ███ ▒███│
│                                                                                                       ▒▒██████ │
│                                                                                                        ▒▒▒▒▒▒  │
└────────────────────────────────────────────────────────────────────────────────────────────────────────────────┘";
            Console.WriteLine(title);

            Console.SetCursorPosition(50, 18);
            Console.WriteLine("게임 시작");
            Console.SetCursorPosition(50, 20);
            Console.WriteLine("게임 종료");


            while (true)
            {
                int a = InputKey(2);

                if (a == 1)
                {
                    Console.SetCursorPosition(48, 18);
                    Console.WriteLine("▶");
                    Console.SetCursorPosition(48, 20);
                    Console.WriteLine(" ");

                    if (inputEnter == true)
                    {
                    }
                }


                if (a == 2)
                {
                    Console.SetCursorPosition(48, 20);
                    Console.WriteLine("▶");
                    Console.SetCursorPosition(48, 18);
                    Console.WriteLine(" ");
                    if (inputEnter == true)
                    {
                        break;
                    }
                }
            }
        }



    }
}
