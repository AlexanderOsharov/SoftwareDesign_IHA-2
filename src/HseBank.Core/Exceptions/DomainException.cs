namespace HseBank.Core.Exceptions;

/// <summary>
/// Исключение, возникающее при нарушении бизнес-правил доменной модели.
/// </summary>
public class DomainException : Exception
{
    /// <summary>
    /// Создает новое исключение с указанным сообщением об ошибке.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    public DomainException(string message) : base(message) { }

    /// <summary>
    /// Создает новое исключение с указанным сообщением об ошибке и внутренним исключением.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    /// <param name="inner">Внутреннее исключение.</param>
    public DomainException(string message, Exception inner) : base(message, inner) { }
}
