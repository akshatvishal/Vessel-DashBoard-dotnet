using Dapper;
using Vessels_crud.Models.Entities;

namespace Vessels_crud.Data;

public class VesselRepository : IVesselRepository
{
    private readonly DapperDBContext _dbContext;

    public VesselRepository(DapperDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> CreateAsync(Vessel vessel)
    {
        const string sql = @"INSERT INTO Vessels (Id, Name, IMO, MMSI, flag, vesselType, status)
                             VALUES (@Id, @Name, @IMO, @MMSI, @flag, @vesselType, @status)";

        using var connection = _dbContext.CreateConnection();
        return await connection.ExecuteAsync(sql, new
        {
            vessel.Id,
            vessel.Name,
            vessel.IMO,
            vessel.MMSI,
            vessel.flag,
            vessel.vesselType,
            status = (int)vessel.status
        });
    }

    public async Task<int> DeleteAsync(Guid id)
    {
        const string sql = "DELETE FROM Vessels WHERE Id = @Id";
        using var connection = _dbContext.CreateConnection();
        return await connection.ExecuteAsync(sql, new { Id = id });
    }

    public async Task<IEnumerable<Vessel>> GetAllAsync()
    {
        const string sql = "SELECT Id, Name, IMO, MMSI, flag, vesselType, status FROM Vessels";
        using var connection = _dbContext.CreateConnection();
        var result = await connection.QueryAsync<Vessel>(sql);
        return result;
    }

    public async Task<Vessel?> GetByIdAsync(Guid id)
    {
        const string sql = "SELECT Id, Name, IMO, MMSI, flag, vesselType, status FROM Vessels WHERE Id = @Id";
        using var connection = _dbContext.CreateConnection();
        var result = await connection.QueryFirstOrDefaultAsync<Vessel>(sql, new { Id = id });
        return result;
    }

    public async Task<int> UpdateAsync(Vessel vessel)
    {
        const string sql = @"UPDATE Vessels SET
                             Name = @Name,
                             IMO = @IMO,
                             MMSI = @MMSI,
                             flag = @flag,
                             vesselType = @vesselType,
                             status = @status
                             WHERE Id = @Id";

        using var connection = _dbContext.CreateConnection();
        return await connection.ExecuteAsync(sql, new
        {
            vessel.Name,
            vessel.IMO,
            vessel.MMSI,
            vessel.flag,
            vessel.vesselType,
            status = (int)vessel.status,
            vessel.Id
        });
    }
}
