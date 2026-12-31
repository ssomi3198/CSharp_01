using System;

class Program
{
    static void Main()
    {
        //  int health;

        //  health = 20;
        //      Console.WriteLine(health);

        //  health = 30; 
        //      Console.WriteLine(health);

        //  health = health - 15;
        //      Console.WriteLine(health);

        //  health = health + 3; 
        //      Console.WriteLine(health);

        //  health *= 4; 
        //      Console.WriteLine(health);

        //  int damage = 3;

        //  health -= damage; 
        //      Console.WriteLine(health);

        //  int heal = 2;

        //  health += heal; 
        //      Console.WriteLine(health);

        //  float moveSpeed = 2.5f;
        //      Console.WriteLine($"moveSpeed : {moveSpeed}");

        //  double preciseValue =2.53452;
        //      Console.WriteLine($"preciseValue : {preciseValue}");

        //  bool hasShield = false;
        //      Console.WriteLine($"hasShield : {hasShield}");

        //  string playerName = "ssomi";
        //      Console.WriteLine($"playerName : {playerName}");


        // // ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ

        //      Console.WriteLine($"3 + 1 = {3 + 1}");
        //      Console.WriteLine($"3 - 1 = {3 - 1}");
        //      Console.WriteLine($"3 * 1 = {3 * 1}");
        //      Console.WriteLine($"3 / 1 = {3 / 1}");

        //  int a = 5;
        //  float b = 1.756f;
        //  double c = 3.45667;

        //      Console.WriteLine($"a + b + c = {a + b + c}");
        //      Console.WriteLine($"a - b - c = {a - b - c}");
        //      Console.WriteLine($"a + b = {a + b}");
        //      Console.WriteLine($"b * c = {b * c}");
        //      Console.WriteLine($"a / b = {a / b}");
        //      Console.WriteLine($"b / c = {b / c}");

        //  int a1 = 2;
        //      Console.WriteLine($"a / a1 = {a / a1}");
        //      Console.WriteLine($"a % a1 = {a % a1}");


        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ

        //      Console.WriteLine("캐릭터 이름을 입력하세요.");
        //  playerName = Console.ReadLine();
        //      Console.WriteLine($"플레이어 이름 : {playerName}");

        //      Console.WriteLine("캐릭터 이름을 입력하세요.");
        //  string? PlayerName = Console.ReadLine();

        //  int health1 = 20;
        //  int damage1 = 7;
        //  int heal1 = 5;
        //      Console.WriteLine($"{PlayerName}의 공격 전 체력: {health1}");

        //  health1 -= damage1;
        //      Console.WriteLine($"피해량: {damage1}");
        //      Console.WriteLine($"{PlayerName}의 공격 후 체력: {health1}");

        //      Console.WriteLine($"{PlayerName}의 힐 전 체력: {health1}");

        //  health1 += heal1;
        //      Console.WriteLine($"힐: {heal1}");
        //      Console.WriteLine($"{PlayerName}의 힐 후 체력: {health1}");

        //      Console.WriteLine("캐릭터 이름을 입력하세요.");
        //  string? PlayerName1 = Console.ReadLine();


        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ

        //  int health2 = 20;
        //  int damage2 = 7;
        //  int heal2 = 5;

        //  while (health2 > 0)
        // {
        //      Console.WriteLine($"{PlayerName1}의 현재 체력: {health2}");

        //      Console.WriteLine("무엇을 하시겟습니까?");
        //      Console.WriteLine("1. 공격하기");
        //      Console.WriteLine("2. 회복하기");

        //      Console.WriteLine("번호를 입혁하세요.");
        //  string? choice = Console.ReadLine();

        //  if (choice == "1")
        // {
        //  health2 -= damage2;

        //      Console.WriteLine($"{PlayerName1}이(가) 공격했습니다.");
        //      Console.WriteLine($"피해량: {damage2}");
        //      Console.WriteLine($"남은 체력: {health2}");

        // }
        //  else if (choice =="2")
        // {
        //  health2 += heal2;
        //      Console.WriteLine($"{PlayerName1}이(가) 회복했습니다!");
        //      Console.WriteLine($"회복량: {heal2}");
        //      Console.WriteLine($"현재 체력: {health2}");

        // }
        //  else
        // {
        //      Console.WriteLine("잘못된 번호입니다!");
        // }
        // }

        //  if (health2 <= 0)
        // {
        //      Console.WriteLine($"{PlayerName1}이(가) 쓰러졌습니다!");
        // }


        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ

        // {

        //  Random random = new Random();

        //  int weaponLevel = 0;
        //  int attack = 10;
        //  int protection = 1;

        //  bool weaponDestroyed = false;

        //  while (true)
        // {
        //      Console.WriteLine("\n===== 장비 강화소 =====");

        //      Console.WriteLine($"장비 강화: +{weaponLevel}");
        //      Console.WriteLine($"공격력: {attack}");
        //      Console.WriteLine($"보호권: {protection}개");

        //  if (weaponDestroyed)
        // {
        //      Console.WriteLine("장비가 파괴되었습니다.");
        //  break;
        // }

        //      Console.WriteLine("1. 강화하기");
        //      Console.WriteLine("2. 보호권 구매하기");
        //      Console.WriteLine("3. 종료하기");

        //      Console.Write("선택: ");
        //  string? choice = Console.ReadLine();

        //  if (choice == "1")
        // {
        //  if (weaponLevel >= 10)
        // {
        //      Console.WriteLine("최대 강화 단계입니다.");
        //  continue;
        // }

        //  int successRate = 0;

        //  if (weaponLevel == 0)
        //      successRate = 100;
        //  else if (weaponLevel == 1)
        //      successRate = 80;
        //  else if (weaponLevel == 2)
        //      successRate = 60;
        //  else if (weaponLevel == 3)
        //       successRate = 50;
        //  else if (weaponLevel == 4)
        //      successRate = 45;
        //  else if (weaponLevel == 5)
        //      successRate = 40;
        //  else if (weaponLevel == 6)
        //      successRate = 35;
        //  else if (weaponLevel == 7)
        //      successRate = 30;
        //  else if (weaponLevel == 8)
        //      successRate = 20;
        //  else if (weaponLevel == 9)
        //      successRate = 10;

        //  int randomNumber = random.Next(1, 101);

        //      Console.WriteLine($"성공 확률: {successRate}%");

        //  if (randomNumber <= successRate)
        // {
        //  weaponLevel++;
        //  attack += 10;

        //  System.Threading.Thread.Sleep(500);
        //      Console.WriteLine(".");

        //  System.Threading.Thread.Sleep(500);
        //      Console.WriteLine("..");

        //  System.Threading.Thread.Sleep(500);
        //       Console.WriteLine("...");

        //  System.Threading.Thread.Sleep(500);
        //      Console.WriteLine("강화 성공!");

        // }
        //  else
        // {
        //  System.Threading.Thread.Sleep(500);
        //      Console.WriteLine(".");

        //  System.Threading.Thread.Sleep(500);
        //      Console.WriteLine("..");

        //  System.Threading.Thread.Sleep(500);
        //      Console.WriteLine("...");

        //  System.Threading.Thread.Sleep(500);
        //      Console.WriteLine("강화 실패...");

        //  if (protection > 0)
        // {
        //      Console.WriteLine("보호권을 사용했습니다.");
        //  protection--;

        //      Console.WriteLine("장비가 보호되었습니다.");
        // }
        //  else if (weaponLevel >= 5)
        // {
        //  int destroyNumber = random.Next(1, 101);

        //  if (destroyNumber <= 20)
        // {
        //  weaponDestroyed = true;
        //      Console.WriteLine("장비가 파괴되었습니다.");
        // }
        //  else
        // {
        //      Console.WriteLine("파괴를 피했습니다!");

        //  weaponLevel--;
        //  attack -= 10;
        // }
        // }
        //  else if (weaponLevel >= 3)
        // {
        //  weaponLevel--;
        //  attack -= 10;

        //      Console.WriteLine("강화 단계가 1 하락했습니다.");
        // }
        //  else
        // {
        //      Console.WriteLine("강화 단계가 유지됩니다.");
        // }
        // }
        // }
        //  else if (choice == "2")
        // {
        //  protection++;

        //      Console.WriteLine("보호권 1개를 획득했습니다.");
        // }
        //  else if (choice == "3")
        // {
        //      Console.WriteLine("게임을 종료합니다.");
        //  break;
        // }
        //  else
        // {
        //      Console.WriteLine("잘못된 선택입니다.");
        // }
        // }

        //  if (weaponDestroyed)
        // {
        //      Console.WriteLine("최종 결과: 무기 파괴");
        // }
        //  else
        // {
        //      Console.WriteLine($"최종 강화 단계: +{weaponLevel}");
        //      Console.WriteLine($"최종 공격력: {attack}");
        // }
        // }

        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ

        // int a = 3;
        // int b = 4;

        // bool isA = a >= b;
        // bool isB = a == b;
        // bool isC = !isA;
        //      Console.WriteLine($"isC = {isC}"); 

        // bool isAandB = isA && isB;
        // bool isAOrB = isA || isB;

        //      Console.WriteLine($"isAandB = {isAandB}");
        //      Console.WriteLine($"isAOrB = {isAOrB}");

        // if (isAandB == false)
        // {
        //      Console.WriteLine($"isAandB is false");
        // }

        // else if (isAandB == true)
        // {
        //      Console.WriteLine($"isAandB is true");
        // }

        // else
        // {
        //      Console.WriteLine($"isAandB is false");
        // }

        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ

        // int turn = 1;

        //      Console.WriteLine("<while> is started.");

        //      Console.WriteLine($"turn is {turn}.");

        // while (turn <= 10)
        // {
        // turn += 2;

        //      Console.WriteLine($"turn is {turn}.");
        // }

        //      Console.WriteLine("<while> is over.");

        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ   

        //      Console.WriteLine("<for> is started.");

        // for (int turn = 1; turn <= 3; turn++)
        // {
        //      Console.WriteLine($"turn is {turn}.");
        // }

        //      Console.WriteLine("<for> is over.");

        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ 

        // int[] damages = {1, 2, 3, 4, 5, 6, 7, 8};
        // //int damages = new int {6}

        // int damages_01 = damages[0]; //1
        // int damages_04 = damages[4]; //5

        // int damages_07 = damages[7]; //8

        // int damages_Iength = damages.Length; //8
        // int damages_max_indes = damages.Length -1 //7

        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ 

        // int[] damages = {100, 200, 300, 400, 500, 600, 700, 800};

        // int index = 0;
        // while (index <= damages.Length -1)
        // {
        // int damage = damages[index];

        //      Console.WriteLine($"current damage : {damage}");

        // }

        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ 

        // int health = 25;
        // int[] damages = { 4, 7, 10 };
        // int index = 0;

        // while (index < damages.Length && health > 0)
        // {
        // int damage = damages[index];
        // health = health - damage;
        //      Console.WriteLine($"{index + 1}턴 피해: {damage}, 남은 체력: {health}");
        // index = index + 1;
        // }

        // if (health <= 0)
        // {
        //      Console.WriteLine("전투 종료");
        // }
        // else
        // {
        //      Console.WriteLine("모든 턴 종료");
        // }

        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ 

     
        // {
        // PrintReady();
        // }

        // static void PrintReady()
        // {
        //     Console.WriteLine("준비완료.");
        // }

        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ 

        // Console.WriteLine("캐릭터 이름을 입력하세요.");
        // string? playername = Console.ReadLine();
        // Console.WriteLine($"플레이어 이름 : {playername}");

        // int health = 20;
        // int[] damages = { 5, 7, 2 };
        // int index = 0;

        // while (index < damages.Length && health > 0)
        // {
        //     int damage = damages[index];
        //     health = ApplyDamage(health, damage);
        //     PrintTurn(playername, index + 1, damage, health);
        //     index = index + 1;
        // }

        // if (health <= 0)
        // {
        //     Console.WriteLine(" ┌────────────────┐");
        //     Console.WriteLine(" │    전투 종료   │");
        //     Console.WriteLine(" └────────────────┘");
        // }
        // else
        // {
        //     Console.WriteLine(" ┌────────────────┐");
        //     Console.WriteLine(" │  모든 턴 종료  │");
        //     Console.WriteLine(" └────────────────┘");
        // }

        // static int ApplyDamage(int health, int damage)
        // {
        //     int remainingHealth = health - damage;
        //     return remainingHealth;

        // }

        // static int GetDisplayWidth(string text)
        // {
        //     int width = 0;

        //     foreach (char c in text)
        //     {
        //         width += c > 127 ? 2 : 1;
        //     }

        //     return width;
        // }

        // static string PadDisplay(string text, int width)
        // {
        //     int currentWidth = GetDisplayWidth(text);

        //     return text + new string(' ', Math.Max(0, width - currentWidth));
        // }

        // static void PrintTurn(string? playername, int turn, int damage, int health)
        // {

        //     string displayName = (playername ?? "").Length > 10
        //     ? playername[..10]
        //     : (playername ?? "");

        //     string nameText = PadDisplay(displayName, 10);

        //     Console.WriteLine("┌─────────────────────────────┐");
        //     Console.WriteLine("│          전투 기록          │");
        //     Console.WriteLine("├─────────────────────────────┤");
        //     Console.WriteLine($"│  이름       : {nameText}    │");
        //     Console.WriteLine($"│  {turn}턴 피해량 : {damage,4}          │");
        //     Console.WriteLine($"│  남은 체력  : {health,4}          │");
        //     Console.WriteLine("└─────────────────────────────┘");
        // }

        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ 
        
    //     {
    //     Monster first = new Monster("슬라임", 20);
    //     Monster second = new Monster("고블린", 30);

    //     first.TakeDamage(7);
    //     Console.WriteLine($"{first.Name}: {first.Health}");
    //     Console.WriteLine($"{second.Name}: {second.Health}");
    //     }
    // }
    //     class Monster
    // {
    //     public string Name { get; private set; }
    //     public int Health { get; private set; }

    //     public Monster(string name, int health)
    //     {
    //         Name = name;
    //         Health = health;
    //     }

    //     public void TakeDamage(int damage)
    //     {
    //         Health = Health - damage;
    //         if (Health < 0)
    //         {
    //             Health = 0;
    //         }
    //     }
    // }

        // //ㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡㅡ 
       
    {
 
            Console.WriteLine("캐릭터 이름을 입력해주세요.");

        string? playerName = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(playerName))
            {
                Console.WriteLine("캐릭터 이름을 입력해주세요.");
                return;
            }

//             Monster player = new Monster(playerName, 20);

//         // 슬라임 전투
//         Monster slime = new Monster("슬라임", 10);

//         Console.WriteLine("\n=== 슬라임 전투 ===");

//         int[] slimeDamages = { 5, 7, 2 };

//         foreach (int damage in slimeDamages)
//         {
//             slime.TakeDamage(damage);

//             Console.WriteLine(
//                 $"{slime.Name} 피해량: {damage}, 남은 체력: {slime.Health}");

//             if (slime.Health <= 0)
//             {
//                 Console.WriteLine("슬라임 처치!");
//                 break;
//             }
//         }

//         // 보스 전투
//         Monster boss = new Monster("드래곤", 30);

//         Console.WriteLine("\n=== 보스 전투 ===");

//         int[] bossDamages = { 10, 10, 10 };

//         foreach (int damage in bossDamages)
//         {
//             boss.TakeDamage(damage);

//             Console.WriteLine(
//                 $"{boss.Name} 피해량: {damage}, 남은 체력: {boss.Health}");

//             if (boss.Health <= 0)
//             {
//                 Console.WriteLine("보스 처치!");
//                 break;
//             }
//         }

//         Console.WriteLine("\n=== GAME CLEAR ===");
//     }
// }

// class Monster
// {
//     public string Name { get; private set; }
//     public int Health { get; private set; }

//     public Monster(string name, int health)
//     {
//         Name = name;
//         Health = health;
//     }

//     public void TakeDamage(int damage)
//     {
//         Health = Health - damage;

//         if (Health < 0)
//         {
//             Health = 0;
//         }
     }
}

 }


