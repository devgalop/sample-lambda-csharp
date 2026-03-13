using Amazon.SQS;
using Amazon.SQS.Model;
using deq_lambda_process_manager_stage_1.app.publisher;
using Moq;
using Xunit;

namespace deq_lambda_process_manager_stage_1.Tests
{
    public class PublisherServiceTests
    {
        private const string QueueUrl = "https://sqs.us-east-1.amazonaws.com/123456789012/test-queue";

        private readonly Mock<IAmazonSQS> _sqsClientMock;
        private readonly PublisherService _service;

        public PublisherServiceTests()
        {
            _sqsClientMock = new Mock<IAmazonSQS>();
            _service = new PublisherService(_sqsClientMock.Object, QueueUrl);
        }

        [Fact]
        public async Task SendAsync_ValidMessage_SendsToCorrectQueueWithSerializedBody()
        {
            var message = new Mock<IMessage>();
            message.Setup(m => m.Serialize()).Returns("{\"key\":\"value\"}");

            _sqsClientMock
                .Setup(x => x.SendMessageAsync(It.IsAny<SendMessageRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SendMessageResponse { MessageId = "msg-id-001" });

            var result = await _service.SendAsync(message.Object);

            Assert.Equal("msg-id-001", result);
            _sqsClientMock.Verify(x => x.SendMessageAsync(
                It.Is<SendMessageRequest>(r =>
                    r.QueueUrl == QueueUrl &&
                    r.MessageBody == "{\"key\":\"value\"}"),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task SendAsync_ValidMessage_ReturnsMessageId()
        {
            var message = new Mock<IMessage>();
            message.Setup(m => m.Serialize()).Returns("{}");

            _sqsClientMock
                .Setup(x => x.SendMessageAsync(It.IsAny<SendMessageRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SendMessageResponse { MessageId = "expected-id-xyz" });

            var result = await _service.SendAsync(message.Object);

            Assert.Equal("expected-id-xyz", result);
        }

        [Fact]
        public async Task SendAsync_SQSFails_ThrowsException()
        {
            var message = new Mock<IMessage>();
            message.Setup(m => m.Serialize()).Returns("{}");

            _sqsClientMock
                .Setup(x => x.SendMessageAsync(It.IsAny<SendMessageRequest>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new AmazonSQSException("Queue not found"));

            await Assert.ThrowsAsync<AmazonSQSException>(() => _service.SendAsync(message.Object));
        }

        [Fact]
        public async Task SendAsync_CallsSerializeOnMessage()
        {
            var message = new Mock<IMessage>();
            message.Setup(m => m.Serialize()).Returns("{}");

            _sqsClientMock
                .Setup(x => x.SendMessageAsync(It.IsAny<SendMessageRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new SendMessageResponse { MessageId = "id" });

            await _service.SendAsync(message.Object);

            message.Verify(m => m.Serialize(), Times.Once);
        }
    }
}
