/*
    ======================================================================================================================================
               ДОМАШНЄ ЗАВДАННЯ 01 тема: платформа .NET, структурні та посилальні типи, switch statement і switch expression
    ======================================================================================================================================
*/

//  1. Що відбувається з вашою програмою від натискання F5 до появи першого рядка в консолі?

// ===================================== РІВЕНЬ 1 =====================================

// Кодування для кирилиці
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.Write("Ім'я героя: ");
string heroName = Console.ReadLine() ?? "";     // ?? "" пояснимо в темі про null-оператори

Console.Write("Раса (людина / ельф / гном / орк): ");
string race = Console.ReadLine() ?? "";

Console.Write("Скільки квестів виконано: ");
int quests = int.Parse(Console.ReadLine() ?? "0");

// Початкове значення не потрібне: кожна гілка switch, включно з default, присвоює hp, і компілятор це перевіряє
int hp;

//  3. Що буде в C#, якщо прибрати break після гілки "людина"? Як дати одну гілку двом значенням?
switch (race)
{
    case "людина":
        hp = 100;
        break;
    case "ельф":
        hp = 80;
        break;
    case "гном":
    case "дворф":                               // дві мітки на одну гілку
        hp = 130;
        break;
    case "орк":
        hp = 150;
        break;
    default:
        Console.WriteLine("Невідома раса, гільдія видала стандартну броню");
        hp = 70;
        break;
}

//  4. Чому для жетона зручніше switch expression? Чи важливий порядок гілок з діапазонами через and?
string badge = quests switch
{
    < 0 => "Помилка: квестів не може бути менше нуля",
    0 => "Жетон стажера",
    >= 1 and <= 4 => "Бронзовий жетон",         // діапазони не перетинаються — порядок цих гілок неважливий
    >= 5 and <= 14 => "Срібний жетон",
    >= 15 and <= 29 => "Золотий жетон",
    _ => "Платиновий жетон"                     // 30 і більше; _ завжди остання
};

hp += quests * 3;

//  5. Чому після string guildName = heroName; heroName += " Відважний"; guildName залишиться старою?
Console.WriteLine($"===== Картка гільдії =====" +
                  $"{Environment.NewLine}Ім'я: {heroName} |" +
                  $" Раса: {race} |" +
                  $" Жетон: {badge}{Environment.NewLine}" +
                  $"Здоров'я: {hp}");

// ===================================== РІВЕНЬ 2 =====================================

Console.WriteLine();

int heroHp = hp;
int savedHp = heroHp;                           // копія числа

int[] teamHp = { hp, 120, 90 };

//  2. Чому після удару wrongBackup показує нове здоров'я, а realBackup — старе? Чому savedHp не змінився?
int[] wrongBackup = teamHp;                     // копія ПОСИЛАННЯ: масив той самий
int[] realBackup = new int[3];                  // новий масив
for (int i = 0; i < 3; i++)
{
    realBackup[i] = teamHp[i];                  // копіюємо значення кожного елемента
}

Console.Write("Хто нападає (гоблін / орк / дракон): ");
string enemy = Console.ReadLine() ?? "";

int damage = enemy switch
{
    "гоблін" => 20,
    "орк" => 45,
    "дракон" => 100,
    _ => 10
};

heroHp -= damage;
for (int i = 0; i < 3; i++)
{
    teamHp[i] -= damage;
    if (teamHp[i] < 0)
    {
        teamHp[i] = 0;
    }
}

Console.WriteLine($"heroHp = {heroHp}, savedHp = {savedHp}");
for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"Боєць {i + 1}: зараз {teamHp[i]} | wrongBackup: {wrongBackup[i]} | realBackup: {realBackup[i]}");
}

// ===================================== РІВЕНЬ 3 =====================================

Console.WriteLine();

//  6. Чому золото і ціни зберігаємо в decimal, а не в double?
decimal gold = 50.00M;
int choice;

do
{
    Console.WriteLine($"Золото: {gold:F2}");
    Console.WriteLine("1 — зілля здоров'я (12,50) | 2 — зілля мани (8,75) | 3 — еліксир дракона (35,00) | 0 — вийти");
    Console.Write("Ваш вибір: ");
    choice = int.Parse(Console.ReadLine() ?? "0");

    decimal price = choice switch
    {
        1 => 12.50M,
        2 => 8.75M,
        3 => 35.00M,
        _ => 0M
    };

    if (choice == 0)
    {
        Console.WriteLine("До зустрічі, мандрівнику!");
    }
    else if (price == 0)
    {
        Console.WriteLine("Такого товару немає");
    }
    else if (price > gold)
    {
        Console.WriteLine("Не вистачає золота");
    }
    else
    {
        gold -= price;
        Console.WriteLine($"Куплено! Залишилось: {gold:F2}");
    }
} while (choice != 0);

/*
    1. Що відбувається з вашою програмою від натискання F5 до появи першого рядка в консолі? Назвіть по порядку, хто що робить:
       компілятор C#, IL, збірка, CLR, JIT-компілятор.
    2. (Рівень 2) Чому після удару wrongBackup показує нове здоров'я, а realBackup — старе? І чому savedHp не змінився, хоча
       його теж отримали простим присвоєнням?
    3. У C++ можна «провалитися» з однієї гілки case в наступну, забувши break. Що буде в C#, якщо прибрати break після гілки
       "людина"? Як тоді в C# дати одну гілку двом значенням — "гном" і "дворф"?
    4. Чому для жетона зручніше switch expression, а для раси — switch statement? У прикладі на уроці порядок гілок (< 10, < 30)
       був важливий. Чи важливий він у вашому switch expression з діапазонами через and, і чому?
    5. string — теж посилальний тип. Чому після string guildName = heroName; heroName += " Відважний"; змінна guildName
       залишиться старою, хоча з масивом у рівні 2 вийшло інакше?
    6. (Рівень 3) Чому золото і ціни зберігаємо в decimal, а не в double? Що може піти не так з double після сотні покупок?

    ВІДПОВІДІ НА ЧАСТИНУ «ПОЯСНИ» (еталон для розбору)

    1. 

    2. 

    3. 

    4. 

    5. 

    6. 

*/
