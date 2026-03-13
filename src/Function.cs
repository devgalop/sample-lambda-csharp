using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using deq_lambda_process_manager_stage_1.app.common;
using deq_lambda_process_manager_stage_1.app.monitoring;
using deq_lambda_process_manager_stage_1.app.publisher;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace deq_lambda_process_manager_stage_1
{
    public class Function
    {
        private readonly IMonitoringService _monitoringService;
        private readonly IPublisherService _publisherService;
        private readonly IProcessState _processState;

        public Function()
        {
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<Function>()
                .AddEnvironmentVariables()
                .Build();

            var serviceProvider = Startup.BuildServiceProvider(configuration);
            _monitoringService = serviceProvider.GetRequiredService<IMonitoringService>();
            _publisherService = serviceProvider.GetRequiredService<IPublisherService>();
            _processState = serviceProvider.GetRequiredService<IProcessState>();
        }

        public Function(
            IMonitoringService monitoringService, 
            IPublisherService publisherService,
            IProcessState processState
        )
        {
            _monitoringService = monitoringService;
            _publisherService = publisherService;
            _processState = processState;
        }

        public async Task FunctionHandler(SQSEvent evnt, ILambdaContext context)
        {
            foreach (var message in evnt.Records)
            {
                await ProcessMessageAsync(message, context);
            }
        }

        private async Task ProcessMessageAsync(SQSEvent.SQSMessage message, ILambdaContext context)
        {
            try
            {
                context.Logger.LogInformation($"Processed message {message.Body}");

                if (string.IsNullOrEmpty(message.Body))
                {
                    context.Logger.LogError($"Invalid message body: {message.Body}");
                    return;
                }

                var request = JsonSerializer.Deserialize<Request>(message.Body);
                if (request is null)
                {
                    context.Logger.LogError("Failed to deserialize message body.");
                    return;
                }

                var table = await _monitoringService.CreateMonitoringTable(new CreateTableRequest(request.ProcessId));
                if (table.Response == "True")
                {
                    context.Logger.LogInformation($"create table correct: {request.ProcessId}");
                }

                var messageId = await _publisherService.SendAsync(request);
                string status;
                if (string.IsNullOrEmpty(messageId))
                {
                    status = "Error: No se pudo encolar el mensaje";
                    context.Logger.LogInformation($"can't send message efactura RegisterId: {request.RegisterId}");
                }
                else
                {
                    status = "Fin proceso parser -> Inicio generacion json de mapeo.";
                    context.Logger.LogInformation($"send message efactura RegisterId: {request.RegisterId} id queue: {messageId}");
                }


                var insert = await _monitoringService.InsertMonitoringLog(new InsertLogRequest(
                    request.ProcessId,
                    string.Empty,
                    request.Channel,
                    _processState.GetState(),
                    status));

                if (insert.Response == "True")
                {
                    context.Logger.LogInformation("insert register table correct");
                }
            }
            catch (Exception e)
            {
                context.Logger.LogError($"Error: {e.Message}");
                throw;
            }
        }
    }
}