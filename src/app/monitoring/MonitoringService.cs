using Dapper;
using System.Data;
using System.Data.SqlClient;

namespace deq_lambda_process_manager_stage_1.app.monitoring
{
    public sealed class MonitoringService : IMonitoringService
    {
        private readonly string _connectionString;

        public MonitoringService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<GenericDatabaseResponse> CreateMonitoringTable(CreateTableRequest request)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<GenericDatabaseResponse>(
                "SP_Create_TempLogs",
                request,
                commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault() ?? new GenericDatabaseResponse("False", "No response from database");
        }

        public async Task<GenericDatabaseResponse> InsertMonitoringLog(InsertLogRequest request)
        {
            using var connection = new SqlConnection(_connectionString);
            var result = await connection.QueryAsync<GenericDatabaseResponse>(
                "SP_Insert_TempLogs",
                request.ToDatabaseRequest(),
                commandType: CommandType.StoredProcedure);
            return result.FirstOrDefault() ?? new GenericDatabaseResponse("False", "No response from database");
        }
    }
}