using Lab1;
using PersonLibrary;
using System;
using System.IO;

/// <summary>
/// Демонстрирует работу классов Person и PersonList
/// и управляет последовательностью выполнения программы.
/// </summary>
internal class Program
{
    /// <summary>
    /// Точка входа в программу.
    /// </summary>
    /// <param name="args">Аргументы командной строки.</param>
    private static void Main(string[] args)
    {
        Person newPerson = new Person(
            "Иван", "Иванов", 0, Gender.Male);

        try
        {
            ConsoleHelper.Read(newPerson);
        }
        catch (EndOfStreamException exception)
        {
            ConsoleHelper.WriteLine(exception.Message);
            return;
        }

        ConsoleHelper.PrintPerson(newPerson);

        ConsoleHelper.WaitForKey();

        ConsoleHelper.WriteLine(
            "Создание двух списков персон, содержащих по три человека...");

        PersonList firstList = new PersonList();
        PersonList secondList = new PersonList();

        Person person1 = Person.GetRandomPerson();
        Person person2 = Person.GetRandomPerson();
        Person person3 = Person.GetRandomPerson();
        Person person4 = Person.GetRandomPerson();
        Person person5 = Person.GetRandomPerson();
        Person person6 = Person.GetRandomPerson();

        ConsoleHelper.WaitForKey();

        ConsoleHelper.WriteLine("Заполнение списков и вывод их содержимого...");

        firstList.Add(person1);
        firstList.Add(person2);
        firstList.Add(person3);

        secondList.Add(person4);
        secondList.Add(person5);
        secondList.Add(person6);

        ConsoleHelper.PrintList(firstList, "Первый список:");
        ConsoleHelper.PrintList(secondList, "Второй список:");

        ConsoleHelper.WaitForKey();

        ConsoleHelper.WriteLine("Добавление нового человека в первый список...");

        Person person7 = new Person(
            "Александр",
            "Александров",
            35,
            Gender.Male);

        firstList.Add(person7);

        ConsoleHelper.PrintList(
            firstList,
            "Первый список после добавления новой персоны:");

        ConsoleHelper.WaitForKey();

        ConsoleHelper.WriteLine(
            "Копирование второго человека из первого списка " +
            "в конец второго списка...");

        Person personToCopy = firstList.GetPerson(1);
        secondList.Add(personToCopy);

        ConsoleHelper.PrintList(firstList, "Первый список:");
        ConsoleHelper.PrintList(secondList, "Второй список:");

        ConsoleHelper.WaitForKey();

        ConsoleHelper.WriteLine(
            "Удаление второго человека из первого списка...");

        firstList.Remove(personToCopy);

        ConsoleHelper.PrintList(firstList, "Первый список:");
        ConsoleHelper.PrintList(secondList, "Второй список:");

        ConsoleHelper.WaitForKey();

        ConsoleHelper.WriteLine("Очистка второго списка...");

        secondList.Clear();

        ConsoleHelper.PrintList(
            secondList,
            $"Второй список (количество человек — {secondList.Count}):");
    }
}
