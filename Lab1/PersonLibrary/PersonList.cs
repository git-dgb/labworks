namespace PersonLibrary
{
    /// <summary>
    /// Представляет список объектов <see cref="Person"/>
    /// с динамическим изменением вместимости массива.
    /// </summary>
    public class PersonList
    {
        /// <summary>
        /// Величина изменения вместимости массива.
        /// </summary>
        private const int ChangeStep = 2;

        /// <summary>
        /// Начальная и минимальная вместимость массива.
        /// </summary>
        private const int InitialCapacity = 10;

        /// <summary>
        /// Массив для хранения ссылок на объекты Person.
        /// </summary>
        private Person[] _persons;

        //TODO: XML+
        /// <summary>
        /// Поле, хранящее количество элементов в списке.
        /// </summary>
        private int _count;

        /// <summary>
        /// Количество элементов, содержащихся в списке.
        /// </summary>
        public int Count
        {
            get
            {
                return _count;
            }
        }

        /// <summary>
        /// Создаёт пустой список с начальной вместимостью,
        /// определяемой константой <see cref="InitialCapacity"/>.
        /// </summary>
        public PersonList()
        {
            _persons = new Person[InitialCapacity];
            _count = 0;
        }

        /// <summary>
        /// Добавляет персону в конец списка.
        /// При необходимости увеличивает вместимость массива.
        /// </summary>
        /// <param name="person">Добавляемая персона.</param>
        /// <exception cref="ArgumentNullException">
        /// Параметр <paramref name="person"/> равен null.
        /// </exception>
        public void Add(Person person)
        {
            if (person == null)
            {
                throw new ArgumentNullException(
                    nameof(person),
                    "Нельзя добавить пустой объект в список.");
            }

            if (_count == _persons.Length)
            {
                Resize(_persons.Length * ChangeStep);
            }

            _persons[_count] = person;
            _count++;
        }

        /// <summary>
        /// Удаляет первое вхождение указанной персоны из списка.
        /// Если персона отсутствует, список не изменяется.
        /// </summary>
        /// <param name="person">Удаляемая персона.</param>
        public void Remove(Person person)
        {
            int removeIndex = IndexOf(person);

            if (removeIndex != -1)
            {
                RemoveAt(removeIndex);
            }
        }

        /// <summary>
        /// Удаляет персону по указанному индексу.
        /// При необходимости уменьшает вместимость массива.
        /// </summary>
        /// <param name="index">Индекс удаляемой персоны.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Индекс находится за пределами списка.
        /// </exception>
        public void RemoveAt(int index)
        {
            ValidateIndex(index);

            for (int i = index; i < _count - 1; i++)
            {
                _persons[i] = _persons[i + 1];
            }

            _count--;
            _persons[_count] = null!;

            //TODO: to const+
            if (_count < _persons.Length / ChangeStep &&
                _persons.Length > InitialCapacity)
            {
                int newCapacity = Math.Max(
                    InitialCapacity, _persons.Length / ChangeStep);

                Resize(newCapacity);
            }
        }

        /// <summary>
        /// Возвращает персону по указанному индексу.
        /// </summary>
        /// <param name="index">Индекс искомой персоны.</param>
        /// <returns>Найденная персона.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Индекс находится за пределами списка.
        /// </exception>
        public Person GetPerson(int index)
        {
            ValidateIndex(index);

            return _persons[index];
        }

        /// <summary>
        /// Возвращает индекс первого вхождения указанной
        /// персоны в список. Поиск выполняется по ссылке.
        /// </summary>
        /// <param name="person">Искомая персона.</param>
        /// <returns>
        /// Индекс персоны или -1, если она отсутствует.
        /// </returns>
        public int IndexOf(Person person)
        {
            for (int i = 0; i < _count; i++)
            {
                if (person == _persons[i])
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>
        /// Удаляет все персоны из списка и восстанавливает
        /// начальную вместимость массива.
        /// </summary>
        public void Clear()
        {
            _persons = new Person[InitialCapacity];
            _count = 0;
        }

        /// <summary>
        /// Изменяет вместимость массива с сохранением
        /// содержащихся в списке элементов.
        /// </summary>
        /// <param name="newCapacity">
        /// Новая вместимость массива.
        /// </param>
        /// <remarks>
        /// Новая вместимость не должна быть меньше
        /// текущего количества элементов списка.
        /// </remarks>
        private void Resize(int newCapacity)
        {
            Person[] personsNew = new Person[newCapacity];

            for (int i = 0; i < _count; i++)
            {
                personsNew[i] = _persons[i];
            }

            _persons = personsNew;
        }

        /// <summary>
        /// Проверяет корректность индекса элемента списка.
        /// </summary>
        /// <param name="index">Проверяемый индекс.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Индекс находится за пределами списка.
        /// </exception>
        private void ValidateIndex(int index)
        {
            if (index < 0 || index >= _count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    "Индекс находится за пределами списка.");
            }
        }
    }
}
