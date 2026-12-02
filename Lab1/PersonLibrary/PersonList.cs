namespace PersonLibrary
{
    /// <summary>
    /// Представляет список объектов Person с динамическим увеличением массива.
    /// </summary>
    public class PersonList
    {
        /// <summary>
        /// Объявление константы - величины изменения размера массива.
        /// </summary>
        private const int GrowthStep = 10;

        /// <summary>
        /// Объявление константы - начального размера массива.
        /// </summary>
        private const int InitialCapacity = 10;

        //TODO: XML+
        /// <summary>
        /// Массив для хранения персон.
        /// </summary>
        private Person[] _persons;
        private int _count;

        /// <summary>
        /// Количество персон в списке.
        /// </summary>
        public int Count
        {
            get
            {
                return _count;
            }
        }

        /// <summary>
        /// Создаёт пустой список с начальной вместимостью 10 элемента.
        /// </summary>
        public PersonList()
        {
            _persons = new Person[InitialCapacity];
            _count = 0;
        }

        /// <summary>
        /// Добавляет персону в конец списка.
        /// При необходимости увеличивает вместимость массива на 10.
        /// </summary>
        /// <param name="person">Персона, которую необходимо добавить.</param>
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
                //TODO: to const+
                Resize(_persons.Length + GrowthStep);
            }

            _persons[_count] = person;
            _count++;
        }

        /// <summary>
        /// Удаляет указанную персону из списка.
        /// </summary>
        /// <param name="person">Персона, которую необходимо удалить.</param>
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
        /// Если индекс находится за пределами списка, ничего не происходит.
        /// </summary>
        /// <param name="index">Индекс удаляемой персоны.</param>
        public void RemoveAt(int index)
        {
            //TODO: back resize+
            ValidateIndex(index);

            for (int i = index; i < _count - 1; i++)
            {
                _persons[i] = _persons[i + 1];
            }

            _count--;
            _persons[_count] = null!;

            if (_count < _persons.Length / 2 &&
                _persons.Length > InitialCapacity)
            {
                int newCapacity = Math.Max(
                    InitialCapacity, _persons.Length / 2);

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
        /// Возвращает индекс указанной персоны в списке.
        /// Если персона не найдена, возвращает -1.
        /// </summary>
        /// <param name="person">Персона, индекс которой необходимо найти.</param>
        /// <returns>Индекс персоны или -1, если она отсутствует.</returns>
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
        /// Удаляет все персоны из списка.
        /// </summary>
        public void Clear()
        {
            _persons = new Person[InitialCapacity];
            _count = 0;
        }

        /// <summary>
        /// Сжатие массива путём создания нового с меньшим размером
        /// </summary>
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
