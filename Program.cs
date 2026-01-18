using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Metrics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using static library.Library;
using static System.Reflection.Metadata.BlobBuilder;

namespace library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string pathPasswords = "Passwords.txt";
            bool exitProgram = false;
            if (!File.Exists(pathPasswords))
            {
                File.Create(pathPasswords).Close();
            }

            while (!exitProgram)
            {
                Console.WriteLine("1.Войти");
                Console.WriteLine("2.Зарегистрироваться");
                Console.WriteLine();
                Console.WriteLine("3.Выйти");
                char n;
                while (true)
                {
                    try
                    {
                        n = Convert.ToChar(Console.ReadLine());
                        Console.WriteLine();
                        break;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                }
                switch (n)
                {
                    case '1':
                        Console.Write("Введите свой логин: ");
                        string login = Console.ReadLine();
                        bool LogIn = LogInToAcc(pathPasswords, login);
                        if (LogIn)
                        {
                            LibraryLogic(login);
                        }
                        break;
                    case '2':
                        bool loginExists = false;
                        string newLogin;
                        while (true)
                        {
                            Console.Write("Введите свой новый логин: ");
                            newLogin = Console.ReadLine();
                            if (newLogin.Contains("&") || newLogin.Contains(":"))
                            {
                                Console.WriteLine("Логин не может содержать знак \"&\" и \":\"");
                                continue;
                            }
                            using (StreamReader sr = new StreamReader(pathPasswords))
                            {
                                string line;
                                while ((line = sr.ReadLine()) != null)
                                {
                                    string[] strings = line.Split(':');
                                    if (strings[0] == newLogin)
                                    {
                                        Console.WriteLine("Этот логин уже существует!");
                                        loginExists = true;
                                        continue;
                                    }
                                }
                            }
                            if (loginExists)
                            {
                                break;
                            }
                            Register(pathPasswords, newLogin);
                            LibraryLogic(newLogin);
                            break;
                        }
                        break;
                    case '3':
                        exitProgram = true;
                        break;
                    default:
                        Console.WriteLine("Введите корректное значение!");
                        break;
                }
            }
            Console.ReadKey();
        }

        static void Register(string path, string login)
        {
            string newPassword;
            while (true)
            {
                Console.Write("Введите свой новый пароль: ");
                newPassword = Console.ReadLine();
                if (newPassword.Contains("&") || newPassword.Contains(":"))
                {
                    Console.WriteLine("Логин не может содержать знак \"&\" и \":\"");
                    continue;
                }
                break;
            }
            StringBuilder stringBuilder = new StringBuilder();
            char[] charArray = newPassword.ToCharArray();
            string alphabet = "abcdefghijklmnopqrstuvwxyz";
            string upAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            for (int i = 0; i < charArray.Length; i++)
            {
                if (char.IsLetter(charArray[i]))
                {
                    int index;
                    if (alphabet.Contains(charArray[i]))
                    {
                        index = alphabet.IndexOf(charArray[i]);
                    }
                    else
                    {
                        index = upAlphabet.IndexOf(charArray[i]);
                    }
                    if (index <= 22)
                    {
                        index += 3;
                    }
                    else
                    {
                        index -= 3;
                    }
                    if (char.IsUpper(charArray[i]))
                    {
                        stringBuilder.Append(upAlphabet[index]);
                    }
                    else
                    {
                        stringBuilder.Append(alphabet[index]);
                    }
                }
                else if (char.IsDigit(charArray[i]))
                {
                    int count = int.Parse(charArray[i].ToString());
                    if (count <= 7)
                    {
                        count += 2;
                    }
                    else
                    {
                        count -= 2;
                    }
                    stringBuilder.Append(count.ToString());
                }
                else
                {
                    stringBuilder.Append(charArray[i]);
                }
            }
            string fixedPassword = stringBuilder.ToString();
            using (StreamWriter sw = new StreamWriter(path, true))
            {
                sw.WriteLine($"{login}:{fixedPassword}");
            }
        }

        static bool LogInToAcc(string path, string login)
        {
            bool userFound = false;
            string realPassword = "";
            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    string[] parts = line.Split(':');
                    if (parts[0] == login)
                    {
                        userFound = true;
                        realPassword = parts[1];
                        break;
                    }
                }
            }

            if (!userFound)
            {
                Console.WriteLine("Не существует пользователя с таким логином");
                return false;
            }

            Console.Write("Введите свой пароль: ");
            string password = Console.ReadLine();

            StringBuilder stringBuilder = new StringBuilder();
            char[] charArray = password.ToCharArray();
            string alphabet = "abcdefghijklmnopqrstuvwxyz";
            string upAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            for (int i = 0; i < charArray.Length; i++)
            {
                if (char.IsLetter(charArray[i]))
                {
                    int index;
                    if (alphabet.Contains(charArray[i]))
                    {
                        index = alphabet.IndexOf(charArray[i]);
                        if (index <= 22)
                        {
                            index += 3;
                        }
                        else
                        {
                            index -= 3;
                        }
                        stringBuilder.Append(alphabet[index]);
                    }
                    else
                    {
                        index = upAlphabet.IndexOf(charArray[i]);
                        if (index <= 22)
                        {
                            index += 3;
                        }
                        else
                        {
                            index -= 3;
                        }
                        stringBuilder.Append(upAlphabet[index]);
                    }
                }
                else if (char.IsDigit(charArray[i]))
                {
                    int count = int.Parse(charArray[i].ToString());
                    if (count <= 7)
                    {
                        count += 2;
                    }
                    else
                    {
                        count -= 2;
                    }
                    stringBuilder.Append(count.ToString());
                }
                else
                {
                    stringBuilder.Append(charArray[i]);
                }
            }

            string encodedPassword = stringBuilder.ToString();

            if (encodedPassword == realPassword)
            {
                Console.WriteLine("Вы вошли в аккаунт!");
                return true;
            }
            else
            {
                Console.WriteLine("Неверный пароль!");
                return false;
            }
        }


        static void LibraryLogic(string login)
        {
            Library library = new Library(login);
            library.StartGetLibrary();
            library.SetYourBooks();
            library.SetWrittenBooks();

            Console.WriteLine($"---Библиотека---\n");
            bool exitProgram = false;
            while (!exitProgram)
            {
                Console.WriteLine("-Команды для пользователя-");
                Console.WriteLine("1.Взять книгу");
                Console.WriteLine("2.Вернуть книгу");
                Console.WriteLine("3.Просмотр всех книг в библиотеке");
                Console.WriteLine("4.Просмотр всех книг у вас");
                Console.WriteLine("5.Просмотр всех прочитанных книг");
                Console.WriteLine("-Команды для админа-");
                Console.WriteLine("6.Добавить книгу в библиотеку");
                Console.WriteLine("7.Удалить книгу из библиотеки");
                Console.WriteLine("8.Редактировать книгу в библиотеке");
                Console.WriteLine();
                Console.WriteLine("9.Выйти");
                Console.WriteLine();
                char n;
                while (true)
                {
                    try
                    {
                        n = Convert.ToChar(Console.ReadLine());
                        Console.WriteLine();
                        break;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine();
                    }
                }
                switch (n)
                {
                    case '1':
                        string bookForTaking;
                        Console.Write("Введите название книги которую хотите взять: ");
                        while (true)
                        {
                            try
                            {
                                bookForTaking = Console.ReadLine();
                                break;
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                                Console.WriteLine("Введите корректное название");
                            }
                        }
                        library.GetBook(bookForTaking);
                        break;
                    case '2':
                        string bookForGivingBack;
                        Console.Write("Введите название книги которую хотите вернуть: ");
                        while (true)
                        {
                            try
                            {
                                bookForGivingBack = Console.ReadLine();
                                break;
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                                Console.WriteLine("Введите корректное название");
                            }
                        }
                        library.GiveBookBack(bookForGivingBack);
                        break;
                    case '3':
                        library.GetAllBooksLibrary();
                        break;
                    case '4':
                        library.GetAllYourBooks();
                        break;
                    case '5':
                        library.GetWrittenBooks();
                        break;
                    case '6':
                        library.AddBook();
                        break;
                    case '7':
                        library.RemoveBook();
                        break;
                    case '8':
                        library.RedactBook();
                        break;
                    case '9':
                        Console.WriteLine("Выход из программы...");
                        library.FullSave();
                        exitProgram = true;
                        break;
                    default:
                        Console.WriteLine("Сделайте выбор от 1 до 7!");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
    public class Library
    {
        private string _pathLibraryBooks = "LibraryBooks.txt";
        private string _pathUsersBooks = "UsersBooks.txt";
        private string _pathWrittenBooks = "WrittenBooks.txt";
        int CountWrittenBooks = 0;
        int CountWrittenPages = 0;
        private List<Book> _books = new List<Book>();
        private List<Book> _writtenBooks = new List<Book>();
        private List<Book> _yourBooks = new List<Book>();
        private string _login;

        public string login
        {
            get { return _login; }
            set { _login = value; }
        }

        public Library(string login)
        {
            this.login = login;
        }
        public List<Book> books
        {
            get { return _books; }
            set
            {
                if (value != null)
                {
                    _books = value;
                }
                else
                {
                    Console.WriteLine("Библиотека не может быть без книг");
                }
            }
        }

        public List<Book> writtenBooks
        {
            get { return _writtenBooks; }
            set
            {
                _writtenBooks = value;
            }
        }



        public List<Book> yourBooks
        {
            get { return _yourBooks; }
            set
            {
                _yourBooks = value;
            }
        }

        public void SetWrittenBooks()
        {
            if (!File.Exists(_pathWrittenBooks))
            {
                File.Create(_pathWrittenBooks).Close();
                return;
            }

            bool contain = false;
            List<string> lines = File.ReadAllLines(_pathWrittenBooks).ToList();

            string[] words;
            writtenBooks.Clear();


            for (int i = 0; i < lines.Count; i++)
            {
                string line = lines[i];

                if (line.Contains(login))
                {
                    contain = true;
                    words = line.Split(':');

                    if (words.Length < 3 || !line.Contains(login))
                    {
                        continue;
                    }
                    CountWrittenBooks = Convert.ToInt32(words[1]);
                    CountWrittenPages = Convert.ToInt32(words[2]);

                    i++;
                    while (i < lines.Count && lines[i].Contains('&'))
                    {
                        string bookLine = lines[i];
                        string[] bookParts = bookLine.Split('&');

                        if (bookParts.Length >= 5)
                        {
                            try
                            {
                                Book book = new Book
                                (
                                    bookParts[0],
                                    bookParts[1],
                                    bookParts[2],
                                    Convert.ToInt32(bookParts[3]),
                                    Convert.ToInt32(bookParts[4])
                                );
                                writtenBooks.Add(book);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                        i++;
                    }
                    break;
                }
            }

            if (!contain)
            {
                Console.WriteLine($"Для пользователя {login} не найдено сохраненных книг");
            }
            else
            {
                Console.WriteLine($"Загружено {writtenBooks.Count} прочитанных книг для пользователя {login}");
            }
        }

        public void SetYourBooks()
        {
            if (!File.Exists(_pathUsersBooks))
            {
                File.Create(_pathUsersBooks).Close();
                return;
            }

            bool contain = false;
            List<string> lines = File.ReadAllLines(_pathUsersBooks).ToList();


            yourBooks.Clear();


            for (int i = 0; i < lines.Count; i++)
            {
                string line = lines[i];


                if (line.Contains(login))
                {
                    contain = true;


                    i++;
                    while (i < lines.Count && lines[i].Contains('&'))
                    {
                        string bookLine = lines[i];
                        string[] bookParts = bookLine.Split('&');

                        if (bookParts.Length >= 5)
                        {
                            try
                            {
                                Book book = new Book
                                (
                                    bookParts[0],
                                    bookParts[1],
                                    bookParts[2],
                                    Convert.ToInt32(bookParts[3]),
                                    Convert.ToInt32(bookParts[4])
                                );
                                yourBooks.Add(book);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                        i++;
                    }
                    break;
                }
            }

            if (!contain)
            {
                Console.WriteLine($"Для пользователя {login} не найдено сохраненных книг");
            }
            else
            {
                Console.WriteLine($"Загружено {yourBooks.Count} книг для пользователя {login}");
            }
        }

        public void StartGetLibrary()
        {
            if (!File.Exists(_pathLibraryBooks))
            {
                books = new List<Book>()
                {
                    new Book("Тарас Бульба", "Гоголь", "Повесть", 1800, 200),
                    new Book("Капитанская дочка", "Пушкин", "Роман", 1850, 150),
                    new Book("Евгений Онегин", "Пушкин", "Роман в стихах", 1825, 230),
                    new Book("Горе от ума", "Грибоедов", "Комедия", 1790, 250)
                };
            }
            else
            {
                List<Book> TimeBooks = new List<Book>();
                using (StreamReader sr = new StreamReader(_pathLibraryBooks))
                {
                    string line;
                    List<string> strings = new List<string>();
                    while ((line = sr.ReadLine()) != null)
                    {
                        strings = line.Split(',').ToList();
                        Book bookTime = new Book(strings[0], strings[1], strings[2], Convert.ToInt32(strings[3]), Convert.ToInt32(strings[4]));
                        TimeBooks.Add(bookTime);
                    }
                }
                books = TimeBooks;
            }
        }
        public void FullSave()
        {
            //Сохранение бибилиотеки
            using (StreamWriter sw = new StreamWriter(_pathLibraryBooks, false))
            {
                string line;
                foreach (Book book in books)
                {
                    line = $"{book.GetName()},{book.GetAuthor()},{book.GetGenre()},{book.GetYear().ToString()},{book.GetPageCount().ToString()}";
                    sw.WriteLine(line);
                }
            }

            //сохранение отдельного пользователя
            if (!File.Exists(_pathUsersBooks))
            {
                File.Create(_pathUsersBooks).Close();
            }
            int index = 0;
            bool contain = false;
            int count;
            List<string> lines = File.ReadAllLines(_pathUsersBooks).ToList();
            //удаляю из списка старую версию списка книг пользователя
            for (int i = 0; i < lines.Count; i++)
            {

                if (lines[i].Contains($"{login}:"))
                {
                    contain = true;
                    index = i;
                    count = 1;
                    if (index + count < lines.Count() && lines[index + count].Contains("&"))
                    {
                        while (index + count < lines.Count() && lines[index + count].Contains("&"))
                        {
                            count++;
                        }
                        lines.RemoveRange(index, count);
                    }
                    else
                    {
                        lines.RemoveAt(index);
                        break;
                    }
                }
            }
            //сохраняю новый список
            File.WriteAllLines(_pathUsersBooks, lines);
            using (StreamWriter sw = new StreamWriter(_pathUsersBooks, true))
            {
                sw.WriteLine($"{login}:");
                string line;
                foreach (Book book in yourBooks)
                {
                    line = $"{book.GetName()}&{book.GetAuthor()}&{book.GetGenre()}&{book.GetYear().ToString()}&{book.GetPageCount().ToString()}";
                    sw.WriteLine(line);
                }
            }

            //сохраняю прочитанные книги
            if (!File.Exists(_pathWrittenBooks))
            {
                File.Create(_pathWrittenBooks).Close();
            }
            int index1 = 0;
            bool contain1 = false;
            int count1;
            List<string> lines1 = File.ReadAllLines(_pathWrittenBooks).ToList();

            for (int i = 0; i < lines1.Count; i++)
            {

                if (lines1[i].Contains($"{login}:"))
                {
                    contain1 = true;
                    index1 = i;
                    count1 = 1;
                    if (index1 + count1 < lines1.Count() && lines1[index1 + count1].Contains("&"))
                    {
                        while (index1 + count1 < lines1.Count() && lines1[index1 + count1].Contains("&"))
                        {
                            count1++;
                        }
                        lines1.RemoveRange(index, count1);
                    }
                    else
                    {
                        lines1.RemoveAt(index1);
                        break;
                    }
                }
            }

            File.WriteAllLines(_pathWrittenBooks, lines1);
            using (StreamWriter sw = new StreamWriter(_pathWrittenBooks, true))
            {
                sw.WriteLine($"{login}:{CountWrittenBooks}:{CountWrittenPages}");
                string linee;
                foreach (Book book in writtenBooks)
                {
                    linee = $"{book.GetName()}&{book.GetAuthor()}&{book.GetGenre()}&{book.GetYear().ToString()}&{book.GetPageCount().ToString()}";
                    sw.WriteLine(linee);
                }
            }
        }

        public void GetBook(string name)
        {
            if (books.Any(n => n.GetName().ToLower() == name.ToLower()))
            {
                Book book = books.FirstOrDefault(n => n.GetName().ToLower() == name.ToLower());
                int indexOfBook = books.IndexOf(book);
                books.RemoveAt(indexOfBook);
                yourBooks.Add(book);
                Console.WriteLine($"Вы взяли книгу {book.GetName()} автора {book.GetAuthor()} жанра {book.GetGenre()}, в ней {book.GetPageCount().ToString()} страниц и она {book.GetYear().ToString()} года написания");
            }
            else
            {
                Console.WriteLine("Такой книги нет в библиотеке");
            }
        }
        public void GiveBookBack(string name)
        {
            if (yourBooks.Any(n => n.GetName().ToLower() == name.ToLower()))
            {
                Book book = yourBooks.FirstOrDefault(n => n.GetName().ToLower() == name.ToLower());
                int indexOfBook = yourBooks.IndexOf(book);
                yourBooks.RemoveAt(indexOfBook);
                writtenBooks.Add(book);
                books.Add(book);
                CountWrittenBooks++;
                CountWrittenPages += book.GetPageCount();
                Console.WriteLine($"Вы вернули книгу {book.GetName()} автора {book.GetAuthor()} жанра {book.GetGenre()}, в ней {book.GetPageCount().ToString()} страниц и она {book.GetYear().ToString()} года написания");
            }
            else
            {
                Console.WriteLine("Такой книги нет у вас");
            }
        }

        public void GetAllBooksLibrary()
        {
            if (books.Any())
            {
                Console.WriteLine("Книги в библиотеке:\n");
                foreach (Book book in books)
                {
                    Console.WriteLine($"{book.GetName()} автора {book.GetAuthor()} жанра {book.GetGenre()}, в ней {book.GetPageCount().ToString()} страниц и она {book.GetYear().ToString()} года написания");
                }
            }
            else
            {
                Console.WriteLine("В библиотеке нет книг!");
            }
        }

        public void GetAllYourBooks()
        {
            if (yourBooks.Any())
            {
                Console.WriteLine("Книги которые у тебя:\n");
                foreach (Book book in yourBooks)
                {
                    Console.WriteLine($"{book.GetName()} автора {book.GetAuthor()} жанра {book.GetGenre()}, в ней {book.GetPageCount().ToString()} страниц и она {book.GetYear().ToString()} года написания");
                }
            }
            else
            {
                Console.WriteLine("У вас нет книг!");
            }
        }

        public void GetWrittenBooks()
        {
            if (writtenBooks.Any())
            {
                Console.WriteLine("Прочитанные книги:\n");
                foreach (Book book in writtenBooks)
                {
                    Console.WriteLine($"{book.GetName()} автора {book.GetAuthor()} жанра {book.GetGenre()}, в ней {book.GetPageCount().ToString()} страниц и она {book.GetYear().ToString()} года написания");
                }
                Console.WriteLine();
                Console.WriteLine($"Вы прочитали {CountWrittenBooks.ToString()} книг или {CountWrittenPages.ToString()} страниц");
            }
            else
            {
                Console.WriteLine("Вы не прочитали ни одной книги");
            }
        }

        public void AddBook()
        {
            string name;
            while (true)
            {
                Console.Write("Введите название книги: ");
                name = Console.ReadLine();
                if (name.Contains(':') || name.Contains('&'))
                {
                    Console.WriteLine("Название книги не может содержать ':' и '&'!");
                    continue;
                }
                break;
            }

            string author;
            while (true)
            {
                Console.Write("Введите имя Автора: ");
                author = Console.ReadLine();
                if (author.Any(char.IsDigit))
                {
                    Console.WriteLine("Имя автора не может содержать цифры!");
                    continue;
                }
                if (author.Contains(':') || author.Contains('&'))
                {
                    Console.WriteLine("Имя автора не может содержать ':' и '&'!");
                    continue;
                }
                break;
            }
            string genre;
            while (true)
            {
                Console.Write("Введите жанр: ");
                genre = Console.ReadLine();
                if (genre.Any(char.IsDigit))
                {
                    Console.WriteLine("Жанр не может содержать цифры!");
                    continue;
                }
                if (genre.Contains(':') || genre.Contains('&'))
                {
                    Console.WriteLine("Жанр не может содержать ':' и '&'!");
                    continue;
                }
                break;
            }

            int pageCount;
            while (true)
            {
                Console.Write("Введите количество страниц: ");
                try
                {
                    pageCount = Convert.ToInt32(Console.ReadLine());
                    if (pageCount <= 0)
                    {
                        Console.WriteLine("Количество страниц не может быть равно нулю");
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            int year;
            while (true)
            {
                Console.Write("Введите год создания: ");
                try
                {
                    year = Convert.ToInt32(Console.ReadLine());
                    if (year <= 1450 || year > DateTime.Now.Year)
                    {
                        Console.WriteLine("Введите корректную дату!");
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            Book book = new Book(name, author, genre, year, pageCount);
            books.Add(book);
            Console.WriteLine($"Вы добавили книгу {book.GetName()} автора {book.GetAuthor()} жанра {book.GetGenre()}, в ней {book.GetPageCount().ToString()} страниц и она {book.GetYear().ToString()} года написания");
        }

        public void RemoveBook()
        {
            string bookForRemoving;
            Console.Write("Введите название книги которую хотите удалить: ");
            while (true)
            {
                try
                {
                    bookForRemoving = Console.ReadLine();
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("Введите корректное название");
                }
            }
            while (true)
            {
                if (books.Any(n => n.GetName().ToLower() == bookForRemoving.ToLower()))
                {
                    Book book = books.FirstOrDefault(n => n.GetName().ToLower() == bookForRemoving.ToLower());
                    books.Remove(book);
                    Console.WriteLine("Книга удалена");
                    break;
                }
                else
                {
                    Console.WriteLine("В библиотеке нет книги с таким названием");
                }
            }
        }
        public void RedactBook()
        {
            string bookForRedacting;
            Console.Write("Введите название книги которую хотите редактировать: ");
            while (true)
            {
                try
                {
                    bookForRedacting = Console.ReadLine();
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine("Введите корректное название");
                }
            }
            while (true)
            {
                if (books.Any(n => n.GetName().ToLower() == bookForRedacting.ToLower()))
                {
                    Book book = books.FirstOrDefault(n => n.GetName().ToLower() == bookForRedacting.ToLower());
                    Console.WriteLine("Книга для редактирования:");
                    Console.WriteLine($"{book.GetName()} автора {book.GetAuthor()} жанра {book.GetGenre()}, в ней {book.GetPageCount().ToString()} страниц и она {book.GetYear().ToString()} года написания");
                    int indexOfBook = books.IndexOf(book);
                    bool exitProgram2 = false;
                    while (!exitProgram2)
                    {
                        Console.WriteLine("Выберите действие:");
                        Console.WriteLine("1.Изменить название");
                        Console.WriteLine("2.Изменить автора");
                        Console.WriteLine("3.Изменить жанр");
                        Console.WriteLine("4.Изменить количество страниц");
                        Console.WriteLine("5.Изменить год написания");
                        Console.WriteLine("6.Закончить редактирование");
                        char n;
                        while (true)
                        {
                            try
                            {
                                n = Convert.ToChar(Console.ReadLine());
                                Console.WriteLine();
                                break;
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                                Console.WriteLine();
                            }
                        }
                        switch (n)
                        {
                            case '1':
                                string newName;
                                Console.Write("Введите новое название для книги: ");
                                newName = Console.ReadLine();
                                books[indexOfBook].SetName(newName);
                                break;
                            case '2':
                                Console.Write("Введите новое имя Автора: ");
                                string newAuthor = Console.ReadLine();
                                books[indexOfBook].SetAuthor(newAuthor);
                                break;
                            case '3':
                                Console.Write("Введите новый жанр: ");
                                string newGenre = Console.ReadLine();
                                books[indexOfBook].SetGenre(newGenre);
                                break;
                            case '4':
                                int newPageCount;
                                while (true)
                                {
                                    Console.Write("Введите новое количество страниц: ");
                                    try
                                    {
                                        newPageCount = Convert.ToInt32(Console.ReadLine());
                                        break;
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                    }
                                }
                                books[indexOfBook].SetPageCount(newPageCount);
                                break;
                            case '5':
                                int newYear;
                                while (true)
                                {
                                    Console.Write("Введите новый год написания книги: ");
                                    try
                                    {
                                        newYear = Convert.ToInt32(Console.ReadLine());
                                        break;
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                    }
                                }
                                books[indexOfBook].SetYear(newYear);
                                break;
                            case '6':
                                Console.WriteLine("Выход из редактирования...");
                                exitProgram2 = true;
                                break;
                            default:
                                Console.WriteLine("Сделайте выбор от 1 до 6!");
                                break;
                        }
                    }
                    break;
                }
                else
                {
                    Console.WriteLine("В библиотеке нет книги с таким названием");
                }
            }
        }

        public class Book
        {
            private string _Name;
            private string _Author;
            private string _Genre;
            private int _year;
            private bool _IsAvaible;
            private int _PageCount;
            public string GetName()
            {
                return _Name;
            }

            public Book(string name, string Author, string genre, int year, int pageCount)
            {
                _Name = name;
                _Author = Author;
                _Genre = genre;
                _year = year;
                _IsAvaible = true;
                _PageCount = pageCount;
            }

            public void SetName(string newName)
            {
                if (newName == _Name)
                {
                    Console.WriteLine("Это существующее название!");
                }
                else if (newName == null)
                {
                    Console.WriteLine("Название не может быть пустым!");
                }
                else if (newName.Contains(':') || newName.Contains('&'))
                {
                    Console.WriteLine("Имя автора не может содержать ':' и '&'!");
                }
                else
                {
                    _Name = newName;
                    Console.WriteLine($"Название данной книги изменено на {newName}");
                }
            }

            public string GetAuthor()
            {
                return _Author;
            }

            public void SetAuthor(string newName)
            {
                if (newName == _Author)
                {
                    Console.WriteLine("Это существующее имя автора!");
                }
                else if (newName == null)
                {
                    Console.WriteLine("Имя автора не может быть пустым!");
                }
                else if (newName.Any(char.IsDigit))
                {
                    Console.WriteLine("Имя автора не может содержать цифры!");
                }
                else if (newName.Contains(':') || newName.Contains('&'))
                {
                    Console.WriteLine("Имя автора не может содержать ':' и '&'!");
                }
                else
                {
                    _Author = newName;
                    Console.WriteLine($"Автор книги {GetName()} изменен на {newName}");
                }
            }

            public string GetGenre()
            {
                return _Genre;
            }

            public void SetGenre(string newName)
            {
                if (newName == _Genre)
                {
                    Console.WriteLine("Это существующий жанр!");
                }
                else if (newName == null)
                {
                    Console.WriteLine("Жанр не может быть пустым!");
                }
                else if (newName.Any(char.IsDigit))
                {
                    Console.WriteLine("Жанр не может содержать цифры!");
                }
                else if (newName.Contains(':') || newName.Contains('&'))
                {
                    Console.WriteLine("Имя автора не может содержать ':' и '&'!");
                }
                else
                {
                    _Genre = newName;
                    Console.WriteLine($"Название жанра книги {GetName()} изменено на {newName}");
                }
            }

            public int GetYear()
            {
                return _year;
            }

            public void SetYear(int newYear)
            {
                if (newYear == _year)
                {
                    Console.WriteLine("Это существующий год!");
                }
                else if (newYear <= 1450 || newYear > DateTime.Now.Year)
                {
                    Console.WriteLine("Введите корректную дату!");
                }
                else
                {
                    _year = newYear;
                    Console.WriteLine("Год изменён");
                }
            }

            public int GetPageCount()
            {
                return _PageCount;
            }

            public void SetPageCount(int newPageCount)
            {
                if (newPageCount == _PageCount)
                {
                    Console.WriteLine("Это существующee количестко страниц!");
                }
                else if (newPageCount <= 0)
                {
                    Console.WriteLine("Количество страниц не может быть равно нулю");
                }
                else
                {
                    _PageCount = newPageCount;
                    Console.WriteLine($"Количество страниц книги{GetName()} изменено на {newPageCount.ToString()}");
                }
            }

            public bool GetIsAvaible()
            {
                return _IsAvaible;
            }

            public void SetIsAvaible(bool isavaible)
            {
                if (isavaible == _IsAvaible)
                {
                    Console.WriteLine("Это существующее значение!");
                }
                else
                {
                    _IsAvaible = isavaible;
                }
            }
        }
    }
}






