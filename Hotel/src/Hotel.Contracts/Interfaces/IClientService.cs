using Hotel.Contracts.Dto;
using Hotel.Domain.Shared.Enums;

namespace Hotel.Contracts.Interfaces;

/// <summary>
/// Описывает операции с клиентами гостиницы
/// </summary>
public interface IClientService
{
    /// <summary>
    /// Возвращает список всех клиентов, отсортированный по ФИО.
    /// </summary>
    /// <returns>Список клиентов.</returns>
    public Task<IReadOnlyList<ClientDto>> GetAllAsync();

    /// <summary>
    /// Возвращает клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>Данные клиента или null, если он не найден.</returns>
    public Task<ClientDto?> GetByIdAsync(int id);

    /// <summary>
    /// Регистрирует нового клиента гостиницы.
    /// </summary>
    /// <param name="client">Данные нового клиента.</param>
    /// <returns>Созданный клиент.</returns>
    public Task<ClientDto> AddAsync(ClientEditDto client);

    /// <summary>
    /// Обновляет информацию о существующем клиенте.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <param name="client">Новые данные клиента.</param>
    /// <returns>true, если данные успешно обновлены; иначе false.</returns>
    public Task<bool> UpdateAsync(int id, ClientEditDto client);

    /// <summary>
    /// Удаляет клиента по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор клиента.</param>
    /// <returns>true, если клиент удалён; иначе false.</returns>
    public Task<bool> DeleteAsync(int id);

    /// <summary>
    /// Возвращает клиентов, проживавших в номерах указанной категории.
    /// Результат отсортирован по ФИО.
    /// </summary>
    /// <param name="category">Категория номера.</param>
    /// <returns>Список уникальных клиентов, проживавших в номерах указанной категории.</returns>
    public Task<IReadOnlyList<ClientDto>> GetByRoomCategoryAsync(RoomCategory category);

    /// <summary>
    /// Возвращает пять клиентов с наибольшей суммарной стоимостью проживания.
    /// </summary>
    /// <returns>Рейтинг клиентов с общей стоимостью их проживания.</returns>
    public Task<IReadOnlyList<TopClientSpendingDto>> GetTopSpendersAsync();
}
