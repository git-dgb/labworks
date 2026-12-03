using PersonLibrary;
using System;
using System.IO;

namespace Lab1
{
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

            // Ввод имени и фамилии.
            while (true)
            {
                string firstName = ReadLine("Введите имя человека:");
                string lastName = ReadLine("Введите фамилию человека:");

                try
                {
                    person.SetFullName(firstName, lastName);
                    break;
                }
                catch (ArgumentException exception)
                {
                    Console.WriteLine($"Ошибка! {exception.Message}");
                }
            }

            // Ввод возраста.
            while (true)
            {
                string line = ReadLine("Введите возраст человека:");

                if (!int.TryParse(line, out int age))
                {
                    Console.WriteLine("Ошибка! Введите целое число.");
                    continue;
                }

                try
                {
                    person.Age = age;
                    break;
                }
                catch (ArgumentOutOfRangeException exception)
                {
                    Console.WriteLine($"Ошибка! {exception.Message}");
                }
            }

            // Ввод пола.
            while (true)
            {
                string line = ReadLine(
                    "Введите пол человека (1 — Мужской, 2 — Женский):");

                line = line.Trim().ToLowerInvariant();

                if (line == "1" || line == "male" || line == "мужской")
                {
                    person.Gender = Gender.Male;
                    break;
                }
                else if (line == "2" || line == "female" || line == "женский")
                {
                    person.Gender = Gender.Female;
                    break;
                }

                Console.WriteLine(
                    "Ошибка! Введите 1 (Мужской) или 2 (Женский).");
            }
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
                case Gender.Male:
                    genderText = "Мужской";
                    break;

                case Gender.Female:
                    genderText = "Женский";
                    break;

                default:
                    throw new InvalidOperationException(
                        "Неизвестное значение пола.");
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
    }
}
