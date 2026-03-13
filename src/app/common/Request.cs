using deq_lambda_process_manager_stage_1.app.publisher;
using System.Text.Json;

namespace deq_lambda_process_manager_stage_1.app.common
{
    public record Request(
        string ProcessType,
        string ProcessId,
        int Part,
        string Channel,
        string RegisterId,
        bool IsDEProcess = true,
        bool IsAnEventuality = false) : IMessage
    {
        public string Serialize()
        {
            return JsonSerializer.Serialize(this, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });
        }
    }
}
