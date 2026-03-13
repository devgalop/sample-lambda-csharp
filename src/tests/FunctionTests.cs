using Amazon.Lambda.SQSEvents;
using Amazon.Lambda.TestUtilities;
using deq_lambda_process_manager_stage_1.app.monitoring;
using deq_lambda_process_manager_stage_1.app.publisher;
using Moq;
using System.Text.Json;
using Xunit;

namespace deq_lambda_process_manager_stage_1.Tests
{
    public class FunctionTests
    {
        private readonly Mock<IMonitoringService> _monitoringServiceMock;
        private readonly Mock<IPublisherService> _publisherServiceMock;
        private readonly Mock<IProcessState> _processStateMock;
        private readonly Function _function;
        private readonly TestLambdaContext _context;

        public FunctionTests()
        {
            _monitoringServiceMock = new Mock<IMonitoringService>();
            _publisherServiceMock = new Mock<IPublisherService>();
            _processStateMock = new Mock<IProcessState>();
            _function = new Function(
                _monitoringServiceMock.Object, 
                _publisherServiceMock.Object, 
                _processStateMock.Object
            );
            _context = new TestLambdaContext();

            _monitoringServiceMock
                .Setup(x => x.CreateMonitoringTable(It.IsAny<CreateTableRequest>()))
                .ReturnsAsync(new GenericDatabaseResponse("True"));

            _monitoringServiceMock
                .Setup(x => x.InsertMonitoringLog(It.IsAny<InsertLogRequest>()))
                .ReturnsAsync(new GenericDatabaseResponse("True"));

            _publisherServiceMock
                .Setup(x => x.SendAsync(It.IsAny<IMessage>()))
                .ReturnsAsync("test-message-id");
        }

        private static SQSEvent BuildSqsEvent(params string[] bodies)
        {
            return new SQSEvent
            {
                Records = bodies.Select(body => new SQSEvent.SQSMessage { Body = body }).ToList()
            };
        }

        private static string BuildValidBody(
            string processId = "PROC-001",
            string channel = "CH1",
            string registerId = "REG-001")
        {
            return JsonSerializer.Serialize(new
            {
                ProcessType = "TYPE_A",
                ProcessId = processId,
                Part = 1,
                Channel = channel,
                RegisterId = registerId,
                IsDEProcess = true,
                IsAnEventuality = false
            });
        }

        [Fact]
        public async Task FunctionHandler_ValidMessage_CallsCreateMonitoringTable()
        {
            var evnt = BuildSqsEvent(BuildValidBody("PROC-001"));

            await _function.FunctionHandler(evnt, _context);

            _monitoringServiceMock.Verify(
                x => x.CreateMonitoringTable(It.Is<CreateTableRequest>(r => r.Cycle == "PROC-001")),
                Times.Once);
        }

        [Fact]
        public async Task FunctionHandler_ValidMessage_CallsPublisherSendAsync()
        {
            var evnt = BuildSqsEvent(BuildValidBody());

            await _function.FunctionHandler(evnt, _context);

            _publisherServiceMock.Verify(x => x.SendAsync(It.IsAny<IMessage>()), Times.Once);
        }

        [Fact]
        public async Task FunctionHandler_ValidMessage_CallsInsertMonitoringLog()
        {
            var evnt = BuildSqsEvent(BuildValidBody("PROC-001", "CH1"));

            await _function.FunctionHandler(evnt, _context);

            _monitoringServiceMock.Verify(
                x => x.InsertMonitoringLog(It.Is<InsertLogRequest>(r =>
                    r.Cycle == "PROC-001" &&
                    r.Channel == "CH1" &&
                    r.StepId == _processStateMock.Object.GetState())),
                Times.Once);
        }

        [Fact]
        public async Task FunctionHandler_ValidMessage_InsertsSuccessStatus_WhenPublishSucceeds()
        {
            _publisherServiceMock
                .Setup(x => x.SendAsync(It.IsAny<IMessage>()))
                .ReturnsAsync("msg-id-123");

            var evnt = BuildSqsEvent(BuildValidBody());

            await _function.FunctionHandler(evnt, _context);

            _monitoringServiceMock.Verify(
                x => x.InsertMonitoringLog(It.Is<InsertLogRequest>(r =>
                    r.Status == "Fin proceso parser -> Inicio generacion json de mapeo.")),
                Times.Once);
        }

        [Fact]
        public async Task FunctionHandler_ValidMessage_InsertsErrorStatus_WhenPublishReturnsEmpty()
        {
            _publisherServiceMock
                .Setup(x => x.SendAsync(It.IsAny<IMessage>()))
                .ReturnsAsync(string.Empty);

            var evnt = BuildSqsEvent(BuildValidBody());

            await _function.FunctionHandler(evnt, _context);

            _monitoringServiceMock.Verify(
                x => x.InsertMonitoringLog(It.Is<InsertLogRequest>(r =>
                    r.Status == "Error: No se pudo encolar el mensaje")),
                Times.Once);
        }

        [Fact]
        public async Task FunctionHandler_EmptyBody_DoesNotProcessAnyService()
        {
            var evnt = BuildSqsEvent(string.Empty);

            await _function.FunctionHandler(evnt, _context);

            _monitoringServiceMock.Verify(x => x.CreateMonitoringTable(It.IsAny<CreateTableRequest>()), Times.Never);
            _publisherServiceMock.Verify(x => x.SendAsync(It.IsAny<IMessage>()), Times.Never);
            _monitoringServiceMock.Verify(x => x.InsertMonitoringLog(It.IsAny<InsertLogRequest>()), Times.Never);
        }

        [Fact]
        public async Task FunctionHandler_PublisherThrowsException_PropagatesError()
        {
            _publisherServiceMock
                .Setup(x => x.SendAsync(It.IsAny<IMessage>()))
                .ThrowsAsync(new Exception("SQS unavailable"));

            var evnt = BuildSqsEvent(BuildValidBody());

            await Assert.ThrowsAsync<Exception>(() => _function.FunctionHandler(evnt, _context));
        }

        [Fact]
        public async Task FunctionHandler_MultipleRecords_ProcessesAll()
        {
            var evnt = BuildSqsEvent(
                BuildValidBody("PROC-001"),
                BuildValidBody("PROC-002"),
                BuildValidBody("PROC-003"));

            await _function.FunctionHandler(evnt, _context);

            _monitoringServiceMock.Verify(x => x.CreateMonitoringTable(It.IsAny<CreateTableRequest>()), Times.Exactly(3));
            _publisherServiceMock.Verify(x => x.SendAsync(It.IsAny<IMessage>()), Times.Exactly(3));
            _monitoringServiceMock.Verify(x => x.InsertMonitoringLog(It.IsAny<InsertLogRequest>()), Times.Exactly(3));
        }
    }
}
