using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

enum Genre
{
    Novel,
    Fantasy,
    Detective,
    Science,
    History,
    Other
}

struct BookRecord
{
    public int TicketNumber;
    public string FullName;
    public DateTime IssueDate;
    public Genre BookGenre;
    public int ReturnTerm;      
    public string Author;
    public string Title;
    public int Year;
    public string Publisher;
    public decimal Price;

    public override string ToString()
    {
        return $"Квиток: {TicketNumber}, ПІП: {FullName}, Видано: {IssueDate:dd.MM.yyyy}, " +
               $"Жанр: {BookGenre}, Термін: {ReturnTerm} дн., Автор: {Author}, Назва: {Title}, " +
               $"Рік: {Year}, Видавництво: {Publisher}, Ціна: {Price} грн";
    }

    public string ToCsv()
    {
        return $"{TicketNumber};{FullName};{IssueDate:dd.MM.yyyy};{BookGenre};{ReturnTerm};" +
               $"{Author};{Title};{Year};{Publisher};{Price}";
    }

    public static BookRecord FromCsv(string line)
    {
        var p = line.Split(';');

        return new BookRecord
        {
            TicketNumber = int.Parse(p[0]),
            FullName = p[1],
            IssueDate = DateTime.Parse(p[2]),
            BookGenre = Enum.Parse<Genre>(p[3]),
            ReturnTerm = int.Parse(p[4]),
            Author = p[5],
            Title = p[6],
            Year = int.Parse(p[7]),
            Publisher = p[8],
            Price = decimal.Parse(p[9])
        };
    }
}

class Program
{
    static string filePath = "books.csv";

    static void Main()
    {
        List<BookRecord> books = LoadFromFile();

        while (true)
        {
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.WriteLine("1 – Додати запис");
            Console.WriteLine("2 – Показати всі записи");
            Console.WriteLine("3 – Пошук по номеру квитка");
            Console.WriteLine("4 – Пошук по автору");
            Console.WriteLine("5 – Пошук по видавництву");
            Console.WriteLine("0 – Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddRecord(books);
                    break;
                case "2":
                    ShowAll(books);
                    break;
                case "3":
                    SearchByTicket(books);
                    break;
                case "4":
                    SearchByAuthor(books);
                    break;
                case "5":
                    SearchByPublisher(books);
                    break;
                case "0":
                    return;
            }
        }
    }

    static void AddRecord(List<BookRecord> books)
    {
        BookRecord b = new BookRecord();

        Console.Write("Номер читацького квитка: ");
        b.TicketNumber = int.Parse(Console.ReadLine());

        Console.Write("П.І.П. абонента: ");
        b.FullName = Console.ReadLine();

        Console.Write("Дата видачі (дд.мм.рррр): ");
        b.IssueDate = DateTime.Parse(Console.ReadLine());

        Console.WriteLine("Жанр (0–Novel, 1–Fantasy, 2–Detective, 3–Science, 4–History, 5–Other): ");
        b.BookGenre = (Genre)int.Parse(Console.ReadLine());

        Console.Write("Термін повернення (в днях): ");
        b.ReturnTerm = int.Parse(Console.ReadLine());

        Console.Write("Автор: ");
        b.Author = Console.ReadLine();

        Console.Write("Назва книги: ");
        b.Title = Console.ReadLine();

        Console.Write("Рік видання: ");
        b.Year = int.Parse(Console.ReadLine());

        Console.Write("Видавництво: ");
        b.Publisher = Console.ReadLine();

        Console.Write("Ціна: ");
        b.Price = decimal.Parse(Console.ReadLine());

        books.Add(b);

        File.AppendAllText(filePath, b.ToCsv() + Environment.NewLine);

        Console.WriteLine("Запис додано успішно!");
    }

    static void ShowAll(List<BookRecord> books)
    {
        if (books.Count == 0)
        {
            Console.WriteLine("Файл порожній.");
            return;
        }

        Console.WriteLine("\n=== Усі записи ===");
        foreach (var b in books)
            Console.WriteLine(b);
    }

    static void SearchByTicket(List<BookRecord> books)
    {
        Console.Write("Введіть номер читацького квитка: ");
        int num = int.Parse(Console.ReadLine());

        var results = books.Where(b => b.TicketNumber == num);

        foreach (var b in results)
            Console.WriteLine(b);

        if (!results.Any())
            Console.WriteLine("Записів не знайдено.");
    }

    static void SearchByAuthor(List<BookRecord> books)
    {
        Console.Write("Введіть автора: ");
        string a = Console.ReadLine().ToLower();

        var results = books.Where(b => b.Author.ToLower().Contains(a));

        foreach (var b in results)
            Console.WriteLine(b);

        if (!results.Any())
            Console.WriteLine("Не знайдено.");
    }

    static void SearchByPublisher(List<BookRecord> books)
    {
        Console.Write("Введіть назву видавництва: ");
        string p = Console.ReadLine().ToLower();

        var results = books.Where(b => b.Publisher.ToLower().Contains(p));

        foreach (var b in results)
            Console.WriteLine(b);

        if (!results.Any())
            Console.WriteLine("Не знайдено.");
    }

    static List<BookRecord> LoadFromFile()
    {
        List<BookRecord> list = new List<BookRecord>();

        if (!File.Exists(filePath))
            return list;

        foreach (var line in File.ReadAllLines(filePath))
        {
            if (!string.IsNullOrWhiteSpace(line))
                list.Add(BookRecord.FromCsv(line));
        }

        return list;
    }
}
