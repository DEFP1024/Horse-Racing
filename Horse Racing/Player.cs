using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horse_Racing
{
    static class Player
    {
        static public int _money = 5000;              //플레이어의 돈
        static public Horse selectHorse;              //선택한 말
        static public int _count = 1;
        static bool inputEnter = false;

        //플레이어에게 위 아래 입력키를 받음
        static public int InputKey(int maxCount, int x, int y, out int b, out bool inputEnter)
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
    }
}
