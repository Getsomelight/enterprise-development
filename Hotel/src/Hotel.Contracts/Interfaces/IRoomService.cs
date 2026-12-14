using Hotel.Contracts.Dto;

namespace Hotel.Contracts.Interfaces;

/// <summary>
/// Описывает операции с гостиничными номерами
/// </summary>
public interface IRoomService
{
    /// <summary>
    /// Возвращает список всех номеров гостиницы.
    /// </summary>
    /// <returns>Список номеров.</returns>
    public Task<IReadOnlyList<RoomDto>> GetAllAsync();

    /// <summary>
    /// Возвращает номер по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор номера.</param>
    /// <returns>Данные номера или null, если он не найден.</returns>
    public Task<RoomDto?> GetByIdAsync(int id);

    /// <summary>
    /// Добавляет новый номер в гостиницу.
    /// </summary>
    /// <param name="room">Данные нового номера.</param>
    /// <returns>Созданный номер.</returns>
    public Task<RoomDto> AddAsync(RoomEditDto room);

    /// <summary>
    /// Обновляет характеристики существующего номера.
    /// </summary>
    /// <param name="id">Идентификатор номера.</param>
    /// <param name="room">Новые данные номера.</param>
    /// <returns>true, если номер успешно обновлён; иначе false.</returns>
    public Task<bool> UpdateAsync(int id, RoomEditDto room);

    /// <summary>
    /// Удаляет номер по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор номера.</param>
    /// <returns>true, если номер удалён; иначе false.</returns>
    public Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Возвращает номера, занятые на указанную дату.
    /// </summary>
    /// <param name="date">Дата проверки занятости номеров.</param>
    /// <returns>Список номеров, находящихся в бронировании на указанную дату.</returns>
    public Task<IReadOnlyList<RoomDto>> GetCurrentBookingsAsync(DateTime date);

    /// <summary>
    /// Возвращает пять наиболее часто бронируемых номеров.
    /// </summary>
    /// <returns>Список пяти номеров с наибольшим количеством бронирований.</returns>
    public Task<IReadOnlyList<RoomBookingCountDto>> GetMostBookedAsync();

    /// <summary>
    /// Возвращает количество бронирований для каждого номера гостиницы.
    /// </summary>
    /// <returns>Список номеров с количеством их бронирований.</returns>
    public Task<IReadOnlyList<RoomBookingCountDto>> GetBookingCountsAsync();
}
