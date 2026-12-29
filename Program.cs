using System;

class Program
{
    static void Main()
    {
        // int integer 정수
        int health;

        health = 20; //20
        Console.WriteLine(health);

        health = 30; //30
        Console.WriteLine(health);

        health = health - 15; //15
        Console.WriteLine(health);

        health = health + 3; //18
        Console.WriteLine(health);

        health *= 4; //72
        Console.WriteLine(health);

        int damage = 3;

        health -= damage; //69
        Console.WriteLine(health);

        int heal = 2;

        health += heal; //71
        Console.WriteLine(health);

        float moveSpeed = 2.5f;
        Console.WriteLine($"moveSpeed : {moveSpeed}");

        double preciseValue =2.53452;
        Console.WriteLine($"preciseValue : {preciseValue}");

        bool hasShield = false;
        Console.WriteLine($"hasShield : {hasShield}");
        
        string playerName = "ssomi";
        Console.WriteLine($"playerName : {playerName}");

        Console.WriteLine($"3 + 1 = {3 + 1}");
        Console.WriteLine($"3 - 1 = {3 - 1}");
        Console.WriteLine($"3 * 1 = {3 * 1}");
        Console.WriteLine($"3 / 1 = {3 / 1}");
        
        int a = 5;
        float b = 1.756f;
        double c = 3.45667;

        Console.WriteLine($"a + b + c = {a + b + c}");
        Console.WriteLine($"a - b - c = {a - b - c}");
        Console.WriteLine($"a + b = {a + b}");
        Console.WriteLine($"b * c = {b * c}");
        Console.WriteLine($"a / b = {a / b}");
        Console.WriteLine($"b / c = {b / c}");

        int a1 = 2;
        Console.WriteLine($"a / a1 = {a / a1}");
        Console.WriteLine($"a % a1 = {a % a1}");

        Console.WriteLine("캐릭터 이름을 입력하세요.");
        playerName = Console.ReadLine();
        Console.WriteLine($"플레이어 이름 : {playerName}");

        Console.WriteLine("캐릭터 이름을 입력하세요.");
        string? PlayerName = Console.ReadLine();

        int health1 = 20;
        int damage1 = 7;
        int heal1 = 5;
        Console.WriteLine($"{PlayerName}의 공격 전 체력: {health1}");
        
        health1 -= damage1;
        Console.WriteLine($"피해량: {damage1}");
        Console.WriteLine($"{PlayerName}의 공격 후 체력: {health1}");

        Console.WriteLine($"{PlayerName}의 힐 전 체력: {health1}");

        health1 += heal1;
        Console.WriteLine($"힐: {heal1}");
        Console.WriteLine($"{PlayerName}의 힐 후 체력: {health1}");

        Console.WriteLine("캐릭터 이름을 입력하세요.");
        string? PlayerName1 = Console.ReadLine();

        int health2 = 20;
        int damage2 = 7;
        int heal2 = 5;

        while (health2 > 0)
        {
        Console.WriteLine($"{PlayerName1}의 현재 체력: {health2}");

        Console.WriteLine("무엇을 하시겟습니까?");
        Console.WriteLine("1. 공격하기");
        Console.WriteLine("2. 회복하기");

        Console.WriteLine("번호를 입혁하세요.");
        string? choice = Console.ReadLine();

        if (choice == "1")
        {
            health2 -= damage2;

            Console.WriteLine($"{PlayerName1}이(가) 공격했습니다.");
            Console.WriteLine($"피해량: {damage2}");
            Console.WriteLine($"남은 체력: {health2}");
        
        }
        else if (choice =="2")
        {
            health2 += heal2;
            Console.WriteLine($"{PlayerName1}이(가) 회복했습니다!");
            Console.WriteLine($"회복량: {heal2}");
            Console.WriteLine($"현재 체력: {health2}");

        }
        else
        {
            Console.WriteLine("잘못된 번호입니다!");
        }
        }

        if (health2 <= 0)
        {
            Console.WriteLine($"{PlayerName1}이(가) 쓰러졌습니다!");
        }
    }
}
