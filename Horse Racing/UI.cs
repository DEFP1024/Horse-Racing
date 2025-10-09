using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Services;
using System.Security;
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

        static string gamescreen = $@"
┌────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┐
│                                                                                                                    │
│────────────────────────────────────────────────────────────────────────────────────────────────────────────────────│
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
│                                                                                                                    │
└────────────────────────────────────────────────────────────────────────────────────────────────────────────────────┘";

        static int _count = 1;
        static bool inputEnter = false;

        static public int InputKey(int maxCount, int x,int y ,out int b)
        {
            inputEnter = false;

            b = y;

            ConsoleKeyInfo _inputKey = Console.ReadKey(true);
             
            switch (_inputKey.Key)
            {
                case ConsoleKey.UpArrow:
                    _count--;
                    if (1 > _count)
                    {
                        _count = maxCount;
                        Console.SetCursorPosition(x, y);
                        Console.WriteLine(" ");

                        b += 2 * maxCount - 2;
                    }

                    else
                    {
                        Console.SetCursorPosition(x, y);
                        Console.WriteLine(" ");
                        b = y - 2;
                    }

                    Console.SetCursorPosition(x, b);
                    Console.WriteLine("▶");

                    return _count;

                case ConsoleKey.DownArrow:
                    _count++;

                    if (maxCount < _count)
                    { 
                        _count = 1;
                        Console.SetCursorPosition(x, y);
                        Console.WriteLine(" ");

                        b -= 2 * maxCount - 2;
                    }

                    else
                    {
                        Console.SetCursorPosition(x, y);
                        Console.WriteLine(" ");
                        b = y + 2;
                    }

                    Console.SetCursorPosition(x, b);
                    Console.WriteLine("▶");

                    return _count;

                case ConsoleKey.Enter:
                    inputEnter = true;
                    return _count;
            }
            return 0;
        }

        static public void PlayerStats()
        {
            Console.SetCursorPosition(1, 2);
            Console.WriteLine($"소지금액 : {Player._money}");
            Console.SetCursorPosition(20, 2);
            Console.WriteLine($"코스 : {RaceCourse<Horse>._raceSize}m");
        }

        #region 타이틀 화면
        static public void Title()
        {
            int x = 48;
            int y = 18;
            int b;

            Console.WriteLine(title);

            Console.SetCursorPosition(50, 18);
            Console.WriteLine("게임 시작");
            Console.SetCursorPosition(50, 20);
            Console.WriteLine("게임 종료");

            Console.SetCursorPosition(x, y);
            Console.WriteLine("▶");

            while (true)
            {
                int a = InputKey(2, x,y,out b);

                y = b;

                if (inputEnter == true)
                {
                    switch (a)
                    {
                        case 1:
                            SelectCourse();
                            break;
                        case 2:
                            break;
                    }

                    break;
                }
            }
        }
        #endregion

        #region 길이를 선택하는 화면과 기능
        static private void SelectCourse()
        {
            int x = 48;
            int y = 20;
            int b;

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

            Console.SetCursorPosition(x, y);
            Console.WriteLine("▶");

            while (true)
            {
                int a = InputKey(3, x ,y,out b);

                y = b;

                if (inputEnter == true)
                {
                    switch(a)
                    {
                        case 1:
                            RaceCourse<Horse>._raceSize = 100;
                            break;
                        case 2:
                            RaceCourse<Horse>._raceSize = 150;
                            break;
                        case 3:
                            RaceCourse<Horse>._raceSize = 200;
                            break;
                    }

                    SelectHorse();
                    break;
                }
            }
        }
        #endregion

        static private void SelectHorse()
        {
            int x = 5;
            int y = 5;
            int b;

            Console.Clear();

            Console.WriteLine(gamescreen);
            PlayerStats();
            
            foreach (var list in RaceCourse<Horse>.horseList)
            {
                list.RandomCondition();
                Console.SetCursorPosition(x, y);
                Console.WriteLine($"이름 : {list._name}");
                Console.SetCursorPosition(50, y);
                Console.WriteLine($"컨디션 : {list._condition}");
                Console.SetCursorPosition(80, y);
                Console.WriteLine($"배당률 : {list._odds}");

                Thread.Sleep(100);

                y+=2;
                
            }

            y = 5;

            Console.SetCursorPosition(x - 2, y);
            Console.WriteLine("▶");

            while (true)
            {
                int a = InputKey(8, x - 2, y,out b);
                y = b;

                if (inputEnter == true)
                {
                    
                    for(int i = 0;i < a; i++)
                    {
                        Player.selectHorse = RaceCourse<Horse>.horseList.Dequeue();
                        RaceCourse<Horse>.horseList.Enqueue(Player.selectHorse);
                    }

                    Console.WriteLine(Player.selectHorse._name);

                    break;
                }

            }

        }
    }
}
 