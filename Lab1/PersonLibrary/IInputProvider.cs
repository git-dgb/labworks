namespace PersonLibrary
{
    /// <summary>
    /// Определяет источник ввода строковых данных.
    /// </summary>
    public interface IInputProvider
    {
        /// <summary>
        /// Возвращает следующую строку ввода.
        /// </summary>
        /// <returns>
        /// Строка ввода или null при завершении потока.
        /// </returns>
        string? ReadLine();
    }
}
