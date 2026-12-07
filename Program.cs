using System.IO;

string put1 = "notes.txt";
string tekst1 = "Моя первая программа для работы с файлами";

File.WriteAllText(put1, tekst1);
Console.WriteLine("Данные записаны в файл.");


Console.WriteLine();
string put2 = "notes.txt";
string tekst2 = File.ReadAllText(put2);

Console.WriteLine("Содержимое файла:");
Console.WriteLine(tekst2);
Console.WriteLine("Количество символов: " + tekst2.Length);


Console.WriteLine();
string put3 = "zametki.txt";
string zametka3 = "Выполнена практическая работа №26";

File.AppendAllText(put3, zametka3 + Environment.NewLine);
Console.WriteLine("Запись добавлена.");


Console.WriteLine();
string[] produkty4 =
{
    "Хлеб",
    "Молоко",
    "Сыр",
    "Яблоки",
    "Вода"
};

File.WriteAllLines("products.txt", produkty4);
Console.WriteLine("Список товаров записан.");


Console.WriteLine();
string[] spisokStud =
{
    "Анна",
    "Иван",
    "Олег",
    "Мария"
};

File.WriteAllLines("students.txt", spisokStud);
Console.WriteLine("Список студентов сохранён.");


Console.WriteLine();
string[] studFile = File.ReadAllLines("students.txt");

Console.WriteLine("Количество записей: " + studFile.Length);

foreach (string st in studFile)
{
    Console.WriteLine(st);
}

for (int i = 0; i < studFile.Length; i++)
{
    Console.WriteLine((i + 1) + ". " + studFile[i]);
}


Console.WriteLine();
string putReport = "report.txt";

if (File.Exists(putReport))
{
    string tekstReport = File.ReadAllText(putReport);

    Console.WriteLine("Файл найден.");
    Console.WriteLine(tekstReport);
}
else
{
    Console.WriteLine("Файл не найден.");
}


Console.WriteLine();
try
{
    string tekst7 = File.ReadAllText("students.txt");

    Console.WriteLine("Содержимое файла:");
    Console.WriteLine(tekst7);
}
catch (FileNotFoundException)
{
    Console.WriteLine("Ошибка: файл не найден.");
}
catch (IOException)
{
    Console.WriteLine("Ошибка при чтении файла.");
}

try
{
    string tekstMissing = File.ReadAllText("missing.txt");

    Console.WriteLine(tekstMissing);
}
catch (FileNotFoundException)
{
    Console.WriteLine("Ошибка: файл не найден.");
}
catch (IOException)
{
    Console.WriteLine("Ошибка при чтении файла.");
}


Console.WriteLine();
string putJournal = "journal.txt";

Console.Write("Введите заметку: ");
string zametka8 = Console.ReadLine() ?? "";

if (string.IsNullOrWhiteSpace(zametka8))
{
    Console.WriteLine("Заметка не введена.");
}
else
{
    File.AppendAllText(putJournal, zametka8 + Environment.NewLine);

    Console.WriteLine("Заметка сохранена.");
    Console.WriteLine("Количество символов в заметке: " + zametka8.Length);
    Console.WriteLine();
    Console.WriteLine("Все заметки:");

    string soderzhimoe8 = File.ReadAllText(putJournal);
    Console.WriteLine(soderzhimoe8);
}


Console.WriteLine();
// задание А
Console.Write("Введите сообщение: ");
string soobshA = Console.ReadLine() ?? "";

File.WriteAllText("message.txt", soobshA);

string prochitanoA = File.ReadAllText("message.txt");
Console.WriteLine("Сообщение из файла: " + prochitanoA);


Console.WriteLine();
// задание Б
string[] pokupki =
{
    "Хлеб",
    "Молоко",
    "Сыр",
    "Яблоки"
};

File.WriteAllLines("shopping.txt", pokupki);

string[] pokupkiFile = File.ReadAllLines("shopping.txt");

Console.WriteLine("Список покупок:");

foreach (string tov in pokupkiFile)
{
    Console.WriteLine(tov);
}


Console.WriteLine();
// вариант 1
Console.Write("Введите сообщение: ");
string soobshV1 = Console.ReadLine() ?? "";

File.WriteAllText("message.txt", soobshV1);

string prochitanoV1 = File.ReadAllText("message.txt");
Console.WriteLine("Содержимое файла: " + prochitanoV1);


Console.WriteLine();
// вариант 2
string[] produktyV2 = { "Хлеб", "Молоко", "Сыр" };

File.WriteAllLines("products.txt", produktyV2);

string[] produktyFile = File.ReadAllLines("products.txt");

Console.WriteLine("Количество записей: " + produktyFile.Length);

foreach (string pr in produktyFile)
{
    Console.WriteLine(pr);
}	