using System.ComponentModel.DataAnnotations;

namespace Hotel.Generator.Options;

/// <summary>Настройки генерации бронирований гостиницы.</summary>
public sealed class GeneratorOptions
{
    /// <summary>Имя раздела конфигурации генератора.</summary>
    public const string SectionName = "Generator";

    /// <summary>Общее количество создаваемых бронирований за один запуск.</summary>
    [Range(1, 10000)]
    public int TotalBookings { get; set; } = 30;

    /// <summary>Количество бронирований между паузами отправки.</summary>
    [Range(1, 1000)]
    public int BatchSize { get; set; } = 5;

    /// <summary>Пауза между группами отправляемых сообщений в секундах.</summary>
    [Range(0, 3600)]
    public int DelayBetweenBatchesSeconds { get; set; } = 2;

    /// <summary>Максимальное количество попыток дождаться доступности API.</summary>
    [Range(1, 30)]
    public int MaxConnectionAttempts { get; set; } = 10;

    /// <summary>Начальная задержка перед повторной проверкой API в секундах.</summary>
    [Range(1, 60)]
    public int InitialRetryDelaySeconds { get; set; } = 1;
}
