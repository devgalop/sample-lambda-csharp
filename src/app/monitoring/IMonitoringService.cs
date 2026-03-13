namespace deq_lambda_process_manager_stage_1.app.monitoring
{
    public record GenericDatabaseResponse(
        string Response, 
        string Description = ""
    );

    public record CreateTableRequest(
        string Cycle
    );

    public enum EProcessState
    {
        CREATE_JSON_DIAN = 1,
        VALIDATE_DOCUMENT = 2,
        CREATE_JSON_COMPOSER = 3,
        COMPOSE_DOCUMENT = 4,
        SEND_DOCUMENT = 5
    }

    public interface IProcessState
    {
        public EProcessState GetState();
    }

    public record ProcessState(string State) : IProcessState
    {
        public EProcessState GetState()
        {
            _ = !Enum.TryParse(
                    State,
                    ignoreCase: true,
                    out EProcessState actualState);
            return actualState;
        }
    }

    public record InsertLogRequest(
        string Cycle, 
        string IdUnico, 
        string Channel, 
        EProcessState StepId, 
        string Status
    )
    {
        public InsertToDatabaseRequest ToDatabaseRequest() => new(Cycle, IdUnico, Channel, (int)StepId, Status);
    };

    public record InsertToDatabaseRequest(
        string Cycle,
        string IdUnico,
        string Channel,
        int StepId,
        string Status
    );

    public interface IMonitoringService
    {
        Task<GenericDatabaseResponse> CreateMonitoringTable(CreateTableRequest request);

        Task<GenericDatabaseResponse> InsertMonitoringLog(InsertLogRequest request);
    }
}