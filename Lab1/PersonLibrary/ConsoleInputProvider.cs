using System;

namespace PersonLibrary
{
    /// <summary>
    /// Читает данные из консоли.
    /// </summary>
    public class ConsoleInputProvider : IInputProvider
    {
        /// <summary>
        /// Считывает строку из консоли.
        /// </summary>
        /// <returns>
        /// Введённая строка или null при завершении потока.
        /// </returns>
        public string? ReadLine()
        {
            return Console.ReadLine();
        }
    }
}
