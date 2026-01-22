using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface IFrameRepository
{
    /// <summary>
    ///     Método para insertar tramas en el historico
    /// </summary>
    /// <param name="frameEntity"></param>
    /// <returns></returns>
    Task<FrameEntity> CreateHistoryFrameAsync(FrameEntity frameEntity);

    Task<List<FrameEntity>> CreateMultipleHistoryFrameAsync(List<FrameEntity> frameEntities);

    /// <summary>
    ///     Método para insertar tramas en el diario
    /// </summary>
    /// <param name="frameEntity"></param>
    /// <returns></returns>
    Task<FrameEntity> CreateDiaryFrameAsync(FrameEntity frameEntity);

    Task<List<FrameEntity>> CreateMultipleDiaryFrameAsync(List<FrameEntity> frameEntities,
        CancellationToken ct = default);

    Task<FrameEntity> CreateProcessedFrameAsync(FrameEntity entity);

    /// <summary>
    ///     Delete multiple frames
    /// </summary>
    /// <param name="entities"></param>
    /// <returns></returns>
    Task<bool> DeleteMultiple(List<FrameEntity> entities);

    Task<bool> DeleteOneAsync(FrameEntity entity);
}