using Amazon;
using Amazon.Runtime;
using Amazon.SQS;
using deq_lambda_process_manager_stage_1.app.common;
using deq_lambda_process_manager_stage_1.app.monitoring;
using deq_lambda_process_manager_stage_1.app.publisher;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace deq_lambda_process_manager_stage_1
{
    internal static class Startup
    {
        internal static IServiceProvider BuildServiceProvider(IConfiguration configuration)
        {
            string awsAccessKey = configuration["USER_ACCESS_KEY"]
                ?? throw new MissingEnvironmentVariableException("USER_ACCESS_KEY");
            string awsSecretKey = configuration["USER_SECRET_KEY"]
                ?? throw new MissingEnvironmentVariableException("USER_SECRET_KEY");
            string connectionString = configuration["DATABASE_CONNECTION_STRING"]
                ?? throw new MissingEnvironmentVariableException("DATABASE_CONNECTION_STRING");
            string queueUrl = configuration["AWS_DESTINATION_QUEUE_URL"]
                ?? throw new MissingEnvironmentVariableException("AWS_DESTINATION_QUEUE_URL");
            string processState = configuration["PROCESS_STATE"]
                ?? throw new MissingEnvironmentVariableException("PROCESS_STATE");

            BasicAWSCredentials credentials = new(awsAccessKey, awsSecretKey);

            ServiceCollection services = new();

            services.AddSingleton<IAmazonSQS>(_ => new AmazonSQSClient(credentials, RegionEndpoint.USEast1));
            services.AddSingleton<IPublisherService>(sp =>
                new PublisherService(sp.GetRequiredService<IAmazonSQS>(), queueUrl));
            services.AddSingleton<IProcessState>(_ => new ProcessState(processState));
            services.AddSingleton<IMonitoringService>(_ => new MonitoringService(connectionString));

            return services.BuildServiceProvider();
        }
    }
}
