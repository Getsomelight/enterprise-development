using Hotel.Contracts.Dto;

namespace Hotel.Contracts.Interfaces;

/// <summary>
/// Описывает операции со справочником типов номеров
/// </summary>
public interface IRoomTypeService
{
    /// <summary>
    /// Возвращает список всех типов номеров.
    /// </summary>
    /// <returns>Список типов номеров.</returns>
    public Task<IReadOnlyList<RoomTypeDto>> GetAllAsync();

    /// <summary>
    /// Возвращает тип номера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор типа номера.</param>
    /// <returns>Данные типа номера или null, если он не найден.</returns>
    public Task<RoomTypeDto?> GetByIdAsync(int id);

    /// <summary>
    /// Добавляет новый тип номера в справочник.
    /// </summary>
    /// <param name="roomType">Данные нового типа номера.</param>
    /// <returns>Созданный тип номера.</returns>
    public Task<RoomTypeDto> AddAsync(RoomTypeEditDto roomType);

    /// <summary>
    /// Обновляет характеристики существующего типа номера.
    /// </summary>
    /// <param name="id">Идентификатор типа номера.</param>
    /// <param name="roomType">Новые характеристики типа номера.</param>
    /// <returns>true, если тип номера успешно обновлён; иначе false.</returns>
    public Task<bool> UpdateAsync(int id, RoomTypeEditDto roomType);

    /// <summary>
    /// Удаляет тип номера по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор типа номера.</param>
    /// <returns>true, если тип номера удалён; иначе false.</returns>
    public Task<bool> DeleteAsync(int id);
}
