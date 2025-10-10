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
        static public Queue<T> horseList = new Queue<T>(); // 경기에 참여할 말들의 리스트
        static public Queue<T> goalList; // 골인한 말 리스트
        static public int goalCount;
        static public bool firstGoal;
        static public bool secndGoal;
        static public bool thirdGoal;

        static public void RunHorse()
        {

            int x;
            int y;

            goalList = new Queue<T>();

            goalCount = 0;

            //말들의 골인 상태 초기화
            foreach (var e in horseList)
            {
                e.goalIn = false;
            }

            while (true)
            {
                x = 1;
                y = 6;

                //골 라인 표시
                Console.SetCursorPosition(_raceSize / 3, 5);
                Console.WriteLine("Goal"); 
                
                for (int i = 1; i < 16; i++)
                {
                    Console.SetCursorPosition(_raceSize / 3, 5+i);
                    Console.WriteLine("│");
                }

                Thread.Sleep(500);

                //말들을 라인에 추가
                foreach (var runhorse in horseList)
                {
                    Random randomDistance = new Random();

                    Console.SetCursorPosition(x + (int)runhorse._runDistance, y);
                    Console.WriteLine(" ");

                    // 말이 달려가는 기능
                    if (runhorse._runDistance > 0 && runhorse.goalIn == false)
                    {
                        runhorse._runDistance += (runhorse._speed + runhorse.conditionSpeed) * (randomDistance.NextDouble() * (1 - 0.5) + 0.5);
                        Console.SetCursorPosition(x + (int)runhorse._runDistance, y);
                        Console.WriteLine("🏇");

                        // 플레이어가 선택한 말 표시
                        if (Player.selectHorse._name == runhorse._name)
                        {
                            Console.SetCursorPosition(x + (int)runhorse._runDistance - 2, y + 1);
                            Console.WriteLine("　　　");
                            Console.SetCursorPosition(x + (int)runhorse._runDistance + 1 , y+1);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("▲You");
                            Console.ResetColor();
                        }

                    }

                    // 말이 골에 도착
                    if (runhorse._runDistance >= _raceSize / 3)
                    {

                        Console.SetCursorPosition(x + (int)runhorse._runDistance, y);
                        Console.WriteLine(" ");

                        Console.SetCursorPosition((_raceSize / 3)+ 3, y);
                        Console.WriteLine("🏇");

                        goalList.Enqueue(runhorse);
                        goalCount++;
                        runhorse.goalIn = true;
                        runhorse._runDistance = 1;

                        switch (goalCount)
                        {
                            // 1등으로 들어온 말
                            case 1:
                                Console.SetCursorPosition((_raceSize / 3) + 6, y);
                                Console.WriteLine("🥇");
                                if (Player.selectHorse._name == runhorse._name)
                                {
                                    firstGoal = true;
                                }
                                break;

                            // 2등으로 들어온 말
                            case 2:
                                Console.SetCursorPosition((_raceSize / 3) + 6, y);
                                Console.WriteLine("🥈");
                                if (Player.selectHorse._name == runhorse._name)
                                {
                                    secndGoal = true;
                                }
                                break;

                            // 3등으로 들어온 말
                            case 3:
                                Console.SetCursorPosition((_raceSize / 3) + 6, y);
                                Console.WriteLine("🥉");
                                if (Player.selectHorse._name == runhorse._name)
                                {
                                    thirdGoal = true;
                                }
                                break;

                            default:
                                if (Player.selectHorse._name == runhorse._name)
                                {
                                    firstGoal = false;
                                    secndGoal = false;
                                    thirdGoal = false;
                                }
                                break;
                        }
                    }
                    y +=2;
                }

                // 모두 들어왔을시 결과창으로

                if (goalCount == 8)
                {
                    UI.ResultWindow();
                    break;
                }
            }
        }
    }

}
