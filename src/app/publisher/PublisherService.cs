using Amazon.SQS;
using Amazon.SQS.Model;

namespace deq_lambda_process_manager_stage_1.app.publisher
{
    public sealed class PublisherService : IPublisherService
    {
        private readonly IAmazonSQS _sqsClient;
        private readonly string _queueUrl;

        public PublisherService(IAmazonSQS sqsClient, string queueUrl)
        {
            _sqsClient = sqsClient;
            _queueUrl = queueUrl;
        }

        public async Task<string> SendAsync(IMessage message)
        {
            var sendMessageRequest = new SendMessageRequest
            {
                QueueUrl = _queueUrl,
                MessageBody = message.Serialize()
            };
            var result = await _sqsClient.SendMessageAsync(sendMessageRequest);
            return result.MessageId;
        }
    }
}