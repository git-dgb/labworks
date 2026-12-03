using PersonLibrary;
using System;
using System.IO;

namespace Lab1
{
    //TODO: XML+
    /// <summary>
    /// Предоставляет методы для консольного ввода и вывода
    /// информации о людях и списках людей.
    /// </summary>
    internal class ConsoleHelper
    {
        /// <summary>
        /// Считывает характеристики человека из консоли.
        /// При ошибке запрашивает данные повторно.
        /// </summary>
        /// <param name="person">Изменяемая персона.</param>
        /// <exception cref="EndOfStreamException">
        /// Поток ввода завершён до окончания ввода данных.
        /// </exception>
        public static void Read(Person person)
        {
            ArgumentNullException.ThrowIfNull(person);

            string firstName = string.Empty;

            ReadWithRetry(() =>
            {
                firstName = Person.ValidateFirstName(
                    ReadLine("Введите имя человека:"));
            });

            ReadWithRetry(() =>
            {
                string lastName = ReadLine(
                    "Введите фамилию человека:");

                person.SetFullName(firstName, lastName);
            });

            ReadWithRetry(() =>
            {
                string line = ReadLine("Введите возраст человека:");

                if (!int.TryParse(line, out int age))
                {
                    throw new ArgumentException(
                        "Введите целое число.");
                }

                person.Age = age;
            });

            ReadWithRetry(() =>
            {
                string line = ReadLine(
                    "Введите пол человека (1 — Мужской, 2 — Женский):");

                line = line.Trim().ToLowerInvariant();

                switch (line)
                {
                    case "1":
                    case "male":
                    case "мужской":
                    {
                        person.Gender = Gender.Male;
                        break;
                    }
                    case "2":
                    case "female":
                    case "женский":
                    {
                        person.Gender = Gender.Female;
                        break;
                    }
                    default:
                    {
                        throw new ArgumentException(
                                "Введите 1 (Мужской) или 2 (Женский).");
                    }
                }
            });
        }

        /// <summary>
        /// Выводит приглашение и считывает строку из консоли.
        /// </summary>
        /// <param name="message">Приглашение ко вводу.</param>
        /// <returns>Введённая строка.</returns>
        /// <exception cref="EndOfStreamException">
        /// Поток ввода завершён.
        /// </exception>
        private static string ReadLine(string message)
        {
            Console.WriteLine(message);

            string? line = Console.ReadLine();

            if (line == null)
            {
                throw new EndOfStreamException(
                    "Поток ввода завершён.");
            }

            return line;
        }

        /// <summary>
        /// Выводит информацию о человеке в консоль.
        /// </summary>
        /// <param name="person">Выводимая персона.</param>
        public static void PrintPerson(Person person)
        {
            ArgumentNullException.ThrowIfNull(person);

            string genderText;

            switch (person.Gender)
            {
                //TODO: {}+
                case Gender.Male:
                {
                    genderText = "Мужской";
                    break;
                }

                case Gender.Female:
                {
                    genderText = "Женский";
                    break;
                }

                default:
                {
                        throw new InvalidOperationException(
                            "Неизвестное значение пола.");
                }
            }

            Console.WriteLine($"{person.FirstName} {person.LastName}, " +
                $"возраст: {person.Age}, пол: {genderText}");
        }

        /// <summary>
        /// Выводит содержимое списка с указанным заголовком.
        /// </summary>
        /// <param name="list">Выводимый список.</param>
        /// <param name="title">Заголовок списка.</param>
        public static void PrintList(PersonList list, string title)
        {
            ArgumentNullException.ThrowIfNull(list);

            Console.WriteLine(title);

            for (int i = 0; i < list.Count; i++)
            {
                Person person = list.GetPerson(i);
                PrintPerson(person);
            }

            Console.WriteLine();
        }
        /// <summary>
        /// Приостанавливает выполнение программы
        /// до нажатия клавиши.
        /// </summary>
        public static void WaitForKey()
        {
            if (Console.IsInputRedirected)
            {
                return;
            }

            Console.WriteLine(
                "\nНажмите любую клавишу для продолжения...");

            Console.ReadKey();
            Console.WriteLine();
        }
        /// <summary>
        /// Выводит сообщение в консоль.
        /// </summary>
        /// <param name="message">Выводимое сообщение.</param>
        public static void WriteLine(string message)
        {
            Console.WriteLine(message);
        }
        /// <summary>
        /// Повторяет действие до его успешного выполнения.
        /// При некорректном вводе выводит сообщение об ошибке.
        /// </summary>
        /// <param name="action">Выполняемое действие.</param>
        private static void ReadWithRetry(Action action)
        {
            while (true)
            {
                try
                {
                    action();
                    return;
                }
                catch (ArgumentException exception)
                {
                    Console.WriteLine($"Ошибка! {exception.Message}");
                }
            }
        }
    }
}
