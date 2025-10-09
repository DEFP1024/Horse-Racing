using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Services;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Horse_Racing
{

    
    static class UI
    {

        static string title = @"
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
                        _count--;
                        if (1 > _count)
                        { _count = maxCount; }
                        return _count;
                    case ConsoleKey.DownArrow:
                        _count++;
                        if (maxCount < _count)
                        { _count = 1; }
                        return _count;
                    case ConsoleKey.Enter:
                        inputEnter = true;
                        return _count;
                }
            }
        }

        // 타이틀 화면
        static public void Title()
        {
            Console.WriteLine(title);

            Console.SetCursorPosition(50, 18);
            Console.WriteLine("게임 시작");
            Console.SetCursorPosition(50, 20);
            Console.WriteLine("게임 종료");

            Console.SetCursorPosition(48, 18);
            Console.WriteLine("▶");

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
                        SelectCourse();
                        break;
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

        static public void SelectCourse()
        {
            Console.Clear();

            Console.WriteLine(title);

            Console.SetCursorPosition(50, 18);
            Console.WriteLine("코스 길이");
            Console.SetCursorPosition(50, 20);
            Console.WriteLine("100");
            Console.SetCursorPosition(50, 22);
            Console.WriteLine("150");
            Console.SetCursorPosition(50, 24);
            Console.WriteLine("200");

            Console.SetCursorPosition(48, 20);
            Console.WriteLine("▶");

            while (true)
            {
                int a = InputKey(3);

                if (a == 1)
                {
                    Console.SetCursorPosition(48, 20);
                    Console.WriteLine("▶");
                    Console.SetCursorPosition(48, 22);
                    Console.WriteLine(" ");
                    Console.SetCursorPosition(48, 24);
                    Console.WriteLine(" ");

                    if (inputEnter == true)
                    {
                        RaceCourse<Horse>._raceSize = 100;
                        break;
                    }
                }


                if (a == 2)
                {
                    Console.SetCursorPosition(48, 22);
                    Console.WriteLine("▶");
                    Console.SetCursorPosition(48, 20);
                    Console.WriteLine(" ");
                    Console.SetCursorPosition(48, 24);
                    Console.WriteLine(" ");

                    if (inputEnter == true)
                    {
                        RaceCourse<Horse>._raceSize = 150;
                        break;
                    }
                }

                if (a == 3)
                {
                    Console.SetCursorPosition(48, 24);
                    Console.WriteLine("▶");
                    Console.SetCursorPosition(48, 20);
                    Console.WriteLine(" ");
                    Console.SetCursorPosition(48, 22);
                    Console.WriteLine(" ");

                    if (inputEnter == true)
                    {
                        RaceCourse<Horse>._raceSize = 200;
                        break;
                    }
                }
            }

        }

    }
}
