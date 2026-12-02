using System.Text.RegularExpressions;
using System.IO;

namespace PersonLibrary
{
    /// <summary>
    /// Представляет человека и содержит методы для работы с его данными.
    /// </summary>
    public class Person
    {
        /// <summary>
        /// Минимальный допустимый возраст человека.
        /// </summary>
        private const int MinAge = 0;

        /// <summary>
        /// Максимальный допустимый возраст человека.
        /// </summary>
        private const int MaxAge = 123;

        /// <summary>
        /// Минимальный возраст при случайной генерации.
        /// </summary>
        private const int MinRandomAge = 18;

        /// <summary>
        /// Максимальный возраст при случайной генерации.
        /// </summary>
        private const int MaxRandomAge = 100;

        /// <summary>
        /// Шаблон имени или фамилии на русском языке.
        /// </summary>
        private const string RussianNamePattern =
            @"\A[а-яА-ЯёЁ]+(?:[ -][а-яА-ЯёЁ]+)*\z";

        /// <summary>
        /// Шаблон имени или фамилии на английском языке.
        /// </summary>
        private const string EnglishNamePattern =
            @"\A[a-zA-Z]+(?:[ -][a-zA-Z]+)*\z";

        /// <summary>
        /// Массив мужских имён для случайной генерации.
        /// </summary>
        private static readonly string[] _maleNames =
        {
            "Иван", "Александр", "Дмитрий", "Сергей", "Михаил",
            "Андрей", "Максим", "Артём", "Никита", "Владимир"
        };

        /// <summary>
        /// Массив мужских фамилий для случайной генерации.
        /// </summary>
        private static readonly string[] _maleSurnames =
        {
            "Иванов", "Петров", "Матвеев", "Смирнов", "Кузнецов",
            "Попов", "Васильев", "Соколов", "Михайлов", "Новиков"
        };

        /// <summary>
        /// Массив женских имён для случайной генерации.
        /// </summary>
        private static readonly string[] _femaleNames =
        {
            "Алина", "Анна", "Екатерина", "Ольга", "Анастасия",
            "Елена", "Дарья", "Наталья", "София", "Виктория"
        };

        /// <summary>
        /// Массив женских фамилий для случайной генерации.
        /// </summary>
        private static readonly string[] _femaleSurnames =
        {
            "Иванова", "Петрова", "Матвеева", "Смирнова", "Кузнецова",
            "Попова", "Васильева", "Соколова", "Михайлова", "Новикова"
        };

        //TODO: XML+
        /// <summary>
        /// Имя человека.
        /// </summary>
        private string _firstName = string.Empty;

        /// <summary>
        /// Фамилия человека.
        /// </summary>
        private string _lastName = string.Empty;

        /// <summary>
        /// Возраст человека.
        /// </summary>
        private int _age;
        //TODO: remove+-
        /// <summary>
        /// Пол человека.
        /// </summary>
        private Gender _gender;

        /// <summary>
        /// Возвращает или задаёт имя человека.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Имя некорректно или написано другим алфавитом,
        /// чем фамилия.
        /// </exception>
        /// <remarks>
        /// При присваивании выполняется проверка
        /// и нормализация имени.
        /// </remarks>
        public string FirstName
        {
            get
            {
                return _firstName;
            }
            set
            {
                //TODO: validation+
                SetFullName(value, _lastName);
            }
        }

        /// <summary>
        /// Возвращает или задаёт фамилию человека.
        /// </summary>
        /// <exception cref="ArgumentException">
        /// Фамилия некорректна или написана другим алфавитом,
        /// чем имя.
        /// </exception>
        /// <remarks>
        /// При присваивании выполняется проверка
        /// и нормализация фамилии.
        /// </remarks>
        public string LastName
        {
            get
            {
                return _lastName;
            }
            set
            {
                //TODO: validation+
                SetFullName(_firstName, value);
            }
        }

        /// <summary>
        /// Возвращает или задаёт возраст человека
        /// в полных годах.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Возраст находится за пределами диапазона
        /// от <see cref="MinAge"/> до <see cref="MaxAge"/>.
        /// </exception>
        public int Age
        {
            get
            {
                return _age;
            }
            set
            {
                //TODO: validation+
                if (value < MinAge || value > MaxAge)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        value,
                        $"Возраст должен быть в диапазоне " +
                        $"от {MinAge} до {MaxAge} лет.");
                }

                _age = value;
            }
        }


        /// <summary>
        /// Возвращает или задаёт пол человека.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Передано недопустимое значение пола.
        /// </exception>
        public Gender Gender
        {
            get
            {
                return _gender;
            }
            set
            {
                if (!Enum.IsDefined(value))
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        value,
                        "Передано недопустимое значение пола.");
                }

                _gender = value;
            }
        }

        /// <summary>
        /// Создаёт объект человека с заданными характеристиками.
        /// </summary>
        /// <param name="firstName">Имя человека.</param>
        /// <param name="lastName">Фамилия человека.</param>
        /// <param name="age">Возраст человека.</param>
        /// <param name="gender">Пол человека.</param>
        /// <exception cref="ArgumentException">
        /// Имя или фамилия некорректны либо написаны
        /// разными алфавитами.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Передано недопустимое значение возраста или пола.
        /// </exception>
        public Person(
            string firstName,
            string lastName,
            int age,
            Gender gender)
        {
            SetFullName(firstName, lastName);
            Age = age;
            Gender = gender;
        }

        //TODO: refactor+
        /// <summary>
        /// Выводит информацию о человеке.
        /// </summary>
        /// <param name="output">Приёмник вывода.</param>
        /// <exception cref="ArgumentNullException">
        /// Не указан приёмник вывода.
        /// </exception>
        public void Print(IOutputProvider output)
        {
            ArgumentNullException.ThrowIfNull(output);

            output.WriteLine(GetInfo());
        }

        //TODO: refactor+
        /// <summary>
        /// Считывает и проверяет данные о человеке.
        /// При некорректном вводе запрашивает данные повторно.
        /// </summary>
        /// <param name="input">Источник ввода.</param>
        /// <param name="output">Приёмник вывода.</param>
        /// <exception cref="ArgumentNullException">
        /// Источник ввода или приёмник вывода равен null.
        /// </exception>
        /// <exception cref="EndOfStreamException">
        /// Поток ввода завершён до окончания ввода данных.
        /// </exception>
        /// <remarks>
        /// Характеристики человека обновляются последовательно.
        /// </remarks>
        public void Read(
            IInputProvider input,
            IOutputProvider output)
        {
            ArgumentNullException.ThrowIfNull(input);
            ArgumentNullException.ThrowIfNull(output);

            ReadWithRetry(() =>
            {
                string firstName = ReadRequiredLine(
                    input, output, "Введите имя человека:");

                string lastName = ReadRequiredLine(
                    input, output, "Введите фамилию человека:");

                SetFullName(firstName, lastName);
            }, output);

            ReadWithRetry(() =>
            {
                string line = ReadRequiredLine(
                    input, output,
                    $"Введите возраст от {MinAge} до {MaxAge} лет:");

                if (!int.TryParse(line, out int age))
                {
                    throw new FormatException(
                        "Введите целое число.");
                }

                Age = age;
            }, output);

            ReadWithRetry(() =>
            {
                string line = ReadRequiredLine(
                    input, output,
                    "Введите пол человека " +
                    "(1 — Мужской, 2 — Женский):");

                Gender = ParseGender(line);
            }, output);
        }

        /// <summary>
        /// Создаёт человека со случайными характеристиками.
        /// </summary>
        /// <returns>Новый объект класса Person.</returns>
        /// <remarks>
        /// Возраст генерируется в диапазоне от
        /// <see cref="MinRandomAge"/> до
        /// <see cref="MaxRandomAge"/> включительно.
        /// </remarks>
        public static Person GetRandomPerson()
        {
            Random random = Random.Shared;

            Gender gender = random.Next(2) == 0
                ? Gender.Male
                : Gender.Female;

            //TODO: to const+
            int age = random.Next(MinRandomAge, MaxRandomAge + 1);

            //TODO: refactor+
            string[] names = gender == Gender.Male
                ? _maleNames
                : _femaleNames;

            string[] surnames = gender == Gender.Male
                ? _maleSurnames
                : _femaleSurnames;

            string firstName = names[random.Next(names.Length)];
            string lastName = surnames[random.Next(surnames.Length)];

            return new Person(firstName, lastName, age, gender);
        }

        /// <summary>
        /// Проверяет корректность имени или фамилии
        /// и возвращает нормализованную строку.
        /// </summary>
        /// <param name="input">Проверяемая строка.</param>
        /// <param name="fieldName">Название проверяемого поля.</param>
        /// <returns>Нормализованное имя или фамилия.</returns>
        /// <exception cref="ArgumentException">
        /// Строка не соответствует требованиям.
        /// </exception>
        private static string ValidateName(
            string? input, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                throw new ArgumentException(
                    $"{fieldName} не может быть пустым.",
                    nameof(input));
            }

            input = input.Trim();

            bool isRussian = Regex.IsMatch(
                input, RussianNamePattern);

            bool isEnglish = Regex.IsMatch(
                input, EnglishNamePattern);

            if (!isRussian && !isEnglish)
            {
                throw new ArgumentException(
                    $"{fieldName} должно содержать только русские " +
                    "или только английские буквы. " +
                    "Между словами допускается один пробел или дефис.",
                    nameof(input));
            }

            return NormalizeName(input);
        }

        /// <summary>
        /// Приводит имя или фамилию к нормализованному регистру.
        /// </summary>
        /// <param name="input">Строка для нормализации.</param>
        /// <returns>Нормализованная строка.</returns>
        private static string NormalizeName(string input)
        {
            char[] symbols = input.ToLowerInvariant().ToCharArray();

            for (int i = 0; i < symbols.Length; i++)
            {
                if (i == 0 ||
                    symbols[i - 1] == ' ' ||
                    symbols[i - 1] == '-')
                {
                    symbols[i] = char.ToUpperInvariant(symbols[i]);
                }
            }

            return new string(symbols);
        }

        /// <summary>
        /// Проверяет совпадение алфавитов имени и фамилии.
        /// </summary>
        /// <param name="firstName">Имя человека.</param>
        /// <param name="lastName">Фамилия человека.</param>
        /// <exception cref="ArgumentException">
        /// Имя и фамилия написаны разными алфавитами.
        /// </exception>
        private static void EnsureSameLanguage(
            string firstName, string lastName)
        {
            bool firstNameIsRussian =
                Regex.IsMatch(firstName, RussianNamePattern);

            bool lastNameIsRussian =
                Regex.IsMatch(lastName, RussianNamePattern);

            if (firstNameIsRussian != lastNameIsRussian)
            {
                throw new ArgumentException(
                    "Имя и фамилия должны быть написаны " +
                    "на одном алфавите.");
            }
        }

        /// <summary>
        /// Задаёт имя и фамилию человека.
        /// Проверяет их корректность и совпадение алфавитов.
        /// </summary>
        /// <param name="firstName">Имя человека.</param>
        /// <param name="lastName">Фамилия человека.</param>
        /// <exception cref="ArgumentException">
        /// Имя или фамилия некорректны либо написаны
        /// разными алфавитами.
        /// </exception>
        public void SetFullName(string firstName, string lastName)
        {
            string validFirstName = ValidateName(firstName, "Имя");

            string validLastName = ValidateName(lastName, "Фамилия");

            EnsureSameLanguage(validFirstName, validLastName);

            _firstName = validFirstName;
            _lastName = validLastName;
        }

        /// <summary>
        /// Выводит приглашение и считывает строку данных.
        /// </summary>
        /// <param name="input">Источник ввода.</param>
        /// <param name="output">Приёмник вывода.</param>
        /// <param name="message">Приглашение ко вводу.</param>
        /// <returns>Введённая строка.</returns>
        /// <exception cref="EndOfStreamException">
        /// Поток ввода завершён.
        /// </exception>
        private static string ReadRequiredLine(
            IInputProvider input,
            IOutputProvider output,
            string message)
        {
            output.WriteLine(message);

            return input.ReadLine()
                ?? throw new EndOfStreamException(
                    "Поток ввода завершён.");
        }

        /// <summary>
        /// Возвращает строковое представление информации
        /// о человеке.
        /// </summary>
        /// <returns>
        /// Строка, содержащая имя, фамилию, возраст и пол.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// Объект содержит неизвестное значение пола.
        /// </exception>
        public string GetInfo()
        {
            string genderText;

            switch (Gender)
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

            return $"{FirstName} {LastName}, " +
                $"возраст: {Age}, пол: {genderText}";
        }

        /// <summary>
        /// Преобразует строковое представление пола
        /// в значение перечисления Gender.
        /// </summary>
        /// <param name="input">Введённая строка.</param>
        /// <returns>Значение пола человека.</returns>
        /// <exception cref="ArgumentException">
        /// Введено недопустимое значение.
        /// </exception>
        private static Gender ParseGender(string input)
        {
            return input.Trim().ToLowerInvariant() switch
            {
                "1" or "male" or "мужской" => Gender.Male,

                "2" or "female" or "женский" => Gender.Female,

                _ => throw new ArgumentException(
                    "Введите 1 (Мужской) или 2 (Женский).")
            };
        }

        /// <summary>
        /// Повторяет действие до его успешного выполнения.
        /// При ошибке ввода выводит соответствующее сообщение.
        /// </summary>
        /// <param name="action">Выполняемое действие.</param>
        /// <param name="output">Приёмник вывода.</param>
        /// <remarks>
        /// Обрабатывает исключения
        /// <see cref="ArgumentException"/> и
        /// <see cref="FormatException"/>.
        /// Остальные исключения передаются вызывающему коду.
        /// </remarks>
        private static void ReadWithRetry(
            Action action,
            IOutputProvider output)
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
                    output.WriteLine($"Ошибка! {exception.Message}");
                }
                catch (FormatException exception)
                {
                    output.WriteLine($"Ошибка! {exception.Message}");
                }
            }
        }
    }
}
