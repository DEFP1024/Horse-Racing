using System;
using System.Collections.Generic;
using System.Data;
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

        static string gamescreen = @"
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
        static bool inputEnter;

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

            Console.Clear();

            Console.WriteLine(title);

            Console.SetCursorPosition(50, 18);
            Console.WriteLine("게임 시작");
            Console.SetCursorPosition(50, 20);
            Console.WriteLine("게임 종료");

            Console.SetCursorPosition(x, y);
            Console.WriteLine("▶");

            while (true)
            {
                int a = Player.InputKey(2, x,y,out b,out inputEnter);

                y = b;

                if (inputEnter == true)
                {
                    switch (a)
                    {
                        case 1:
                            Player._money = 5000;
                            Player._count = 1;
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
            Console.WriteLine("100m");
            Console.SetCursorPosition(50, 22);
            Console.WriteLine("150m");
            Console.SetCursorPosition(50, 24);
            Console.WriteLine("200m");

            Console.SetCursorPosition(x, y);
            Console.WriteLine("▶");

            while (true)
            {
                int a = Player.InputKey(3, x ,y,out b, out inputEnter);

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

                    Player._count = 1;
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

            Player._count = 1;

            Console.Clear();

            Console.WriteLine(gamescreen);
            PlayerStats();

            if (Player._money <= 0)
            {
                ACSII.ACSIILose();
                Thread.Sleep(3000);
                Title();
            }
            
            foreach (var list in RaceCourse<Horse>.horseList)
            {
                list.RandomCondition();
                list.RandomOdds();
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
                int a = Player.InputKey(8, x - 2, y,out b, out inputEnter);
                y = b;

                if (inputEnter == true)
                {
                    for(int i = 0;i < a; i++)
                    {
                        Player.selectHorse = RaceCourse<Horse>.horseList.Dequeue();
                        RaceCourse<Horse>.horseList.Enqueue(Player.selectHorse);
                    }
                    BattingMoney();
                    break;
                }
            }
        }

        static public void BattingMoney()
        {
            Console.Clear();

            Console.WriteLine(gamescreen);
            PlayerStats();

            Console.SetCursorPosition(25,10);
            Console.WriteLine($"선택한 말 : {Player.selectHorse._name} ");
            Console.SetCursorPosition(25,11);
            Console.WriteLine($"컨디션 : {Player.selectHorse._condition}");
            Console.SetCursorPosition(25,12);
            Console.WriteLine($"배당률 : {Player.selectHorse._odds}");

            while (true)
            {
                bool overMoney = false;

                Console.SetCursorPosition(25, 14);
                Console.Write("금액 : ");
                overMoney = int.TryParse(Console.ReadLine(), out int a);

                if (a <= Player._money && a > 0)
                {
                    Player.selectHorse._battingmoney = a;
                    Player._money -= a;
                    RaceStart();
                    break;  
                }
                BattingMoney();
            }
        }

        static public void RaceStart()
        {
            Console.Clear();

            Console.WriteLine(gamescreen);
            PlayerStats();

            Console.SetCursorPosition(1, 4);
            Console.WriteLine($"배팅 금액 : {Player.selectHorse._battingmoney}");

            RaceCourse<Horse>.RunHorse();
        }

        static public void ResultWindow()
        {
            if (RaceCourse<Horse>.first == true || RaceCourse<Horse>.secnd == true || RaceCourse<Horse>.third == true)
            {
                ACSII.ACSIIWin();
            }

            else
            {
                ACSII.ACSIILose();
            }

            Thread.Sleep(5000);

            if (RaceCourse<Horse>.first == true)
            {
                Player._money += (int)(Player.selectHorse._battingmoney * Player.selectHorse._odds) * 1;
            }

            else if (RaceCourse<Horse>.secnd == true)
            {
                Player._money += (int)((Player.selectHorse._battingmoney * Player.selectHorse._odds) * 0.75);
            }

            else if (RaceCourse<Horse>.third == true)
            {
                Player._money += (int)((Player.selectHorse._battingmoney * Player.selectHorse._odds) * 0.50);
            }

            Thread.Sleep(1000);

            SelectHorse();
        }
    }
}
 