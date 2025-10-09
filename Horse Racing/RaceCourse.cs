using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Horse_Racing
{
    static class RaceCourse <T> where T : Horse
    {
        static public int _raceSize;           // 경기자 크기
        static public Queue<T> horseList; // 경기에 참여할 말들의 리스트
        static public Queue<T> goalHorse;
        static public int goalCount;
        static public bool first;
        static public bool secnd;
        static public bool third;

        static public void RunHorse()
        {

            int x;
            int y;

            goalHorse = new Queue<T>();

            goalCount = 0;

            foreach (var e in horseList)
            {
                e.goalIn = false;
            }

            while (true)
            {
                x = 1;
                y = 6;

                Console.SetCursorPosition(_raceSize / 3, 5);
                Console.WriteLine("Goal"); 
                
                for (int i = 1; i < 16; i++)
                {
                    Console.SetCursorPosition(_raceSize / 3, 5+i);
                    Console.WriteLine("│");
                }

                Thread.Sleep(500);

                foreach (var runhorse in horseList)
                {
                    Random randomDistance = new Random();

                    Console.SetCursorPosition(x + (int)runhorse._runDistance, y);
                    Console.WriteLine(" ");

                    if (runhorse._runDistance > 0 && runhorse.goalIn == false)
                    {
                        runhorse._runDistance += (runhorse._speed + runhorse.conditionSpeed) * (randomDistance.NextDouble() * (1 - 0.5) + 0.5);
                        Console.SetCursorPosition(x + (int)runhorse._runDistance, y);
                        Console.WriteLine("🏇");

                        if (Player.selectHorse._name == runhorse._name)
                        {
                            Console.SetCursorPosition(x + (int)runhorse._runDistance - 2, y + 1);
                            Console.WriteLine("　　 ");
                            Console.SetCursorPosition(x + (int)runhorse._runDistance + 1 , y+1);
                            Console.WriteLine("▲You");
                        }

                    }

                    if (runhorse._runDistance >= _raceSize / 3)
                    {

                        Console.SetCursorPosition(x + (int)runhorse._runDistance, y);
                        Console.WriteLine(" ");

                        Console.SetCursorPosition((_raceSize / 3)+ 3, y);
                        Console.WriteLine("🏇");

                        goalHorse.Enqueue(runhorse);
                        goalCount++;
                        runhorse.goalIn = true;
                        runhorse._runDistance = 1;

                        switch (goalCount)
                        {
                            case 1:
                                Console.SetCursorPosition((_raceSize / 3) + 6, y);
                                Console.WriteLine("🥇");
                                if (Player.selectHorse._name == runhorse._name)
                                {
                                    first = true;
                                }
                                break;

                            case 2:
                                Console.SetCursorPosition((_raceSize / 3) + 6, y);
                                Console.WriteLine("🥈");
                                if (Player.selectHorse._name == runhorse._name)
                                {
                                    secnd = true;
                                }
                                break;

                            case 3:
                                Console.SetCursorPosition((_raceSize / 3) + 6, y);
                                Console.WriteLine("🥉");
                                if (Player.selectHorse._name == runhorse._name)
                                {
                                    third = true;
                                }
                                break;

                            default:
                                if (Player.selectHorse._name == runhorse._name)
                                {
                                    first = false;
                                    secnd = false;
                                    third = false;
                                }
                                break;
                        }
                    }
                    y +=2;
                }

                if (goalCount == 8)
                {
                    UI.ResultWindow();
                    break;
                }
            }
        }
    }

}
