using Hotel.Contracts.Dto;

namespace Hotel.Contracts.Interfaces;

/// <summary>
/// Описывает операции с бронированиями
/// </summary>
public interface IBookingService
{
    /// <summary>
    /// Возвращает список всех бронирований, отсортированный по дате заезда.
    /// </summary>
    /// <returns>Список бронирований.</returns>
    public Task<IReadOnlyList<BookingDto>> GetAllAsync();

    /// <summary>
    /// Возвращает бронирование по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор бронирования.</param>
    /// <returns>Данные бронирования или null, если оно не найдено.</returns>
    public Task<BookingDto?> GetByIdAsync(int id);

    /// <summary>
    /// Создаёт новое бронирование.
    /// </summary>
    /// <param name="booking">Данные для создания бронирования.</param>
    /// <returns>Созданное бронирование.</returns>
    public Task<BookingDto> AddAsync(BookingEditDto booking);

    /// <summary>
    /// Обновляет существующее бронирование.
    /// </summary>
    /// <param name="id">Идентификатор бронирования.</param>
    /// <param name="booking">Новые данные бронирования.</param>
    /// <returns>true, если бронирование успешно обновлено; иначе false.</returns>
    public Task<bool> UpdateAsync(int id, BookingEditDto booking);

    /// <summary>
    /// Удаляет бронирование по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор бронирования.</param>
    /// <returns>true, если бронирование удалено; иначе false.</returns>
    public Task<bool> DeleteAsync(int id);
}
