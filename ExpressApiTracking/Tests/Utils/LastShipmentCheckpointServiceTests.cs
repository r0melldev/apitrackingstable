using System.Net;
using System.Text;
using Moq;
using ExpressApiTracking.Utils;
using Moq.Protected;
using Xunit;
using Xunit.Abstractions;

namespace ExpressApiTracking.Tests.Utils
{
    public class LastShipmentCheckpointServiceTests
    {
        private readonly Mock<IParameterService> _parameterServiceMock;
        private readonly Mock<IHttpClientFactory> _httpClientFactoryMock;
        private readonly LastShipmentCheckpointService _service;
        private readonly ITestOutputHelper _testOutputHelper;

        public LastShipmentCheckpointServiceTests(ITestOutputHelper testOutputHelper)
        {
            _parameterServiceMock = new Mock<IParameterService>();
            _httpClientFactoryMock = new Mock<IHttpClientFactory>();
            _service = new LastShipmentCheckpointService(_httpClientFactoryMock.Object, _parameterServiceMock.Object);
            _testOutputHelper = testOutputHelper;
        }

        [Fact]
        public async Task Initialize_ShouldSetupHttpClientCorrectly()
        {
            // Arrange
            var parameters = new Dictionary<string, string>
            {
                ["url"] = "https://api.example.com",
                ["user"] = "testUser",
                ["password"] = "testPassword"
            };

            _parameterServiceMock.Setup(x => x.GetEsbConfig())
                .ReturnsAsync(parameters);

            // Act
            await _service.Initialize();

            // Assert
            _parameterServiceMock.Verify(x => x.GetEsbConfig(), Times.Once);
        }

        [Fact]
        public async Task GetLastShipmentStatus_WithValidResponse_ShouldReturnLatestStatus()
        {
            // Arrange
            var parameters = new Dictionary<string, string>
            {
                ["url"] = "https://api.example.com",
                ["user"] = "testUser",
                ["password"] = "testPassword"
            };

            _parameterServiceMock.Setup(x => x.GetEsbConfig())
                .ReturnsAsync(parameters);

            await _service.Initialize();

            const string trackingNumber = "123456789";
            const string expectedStatus = "OK";

            var fifteenDaysAgo = DateTime.Now.AddDays(-15).ToString("yyyy-MM-ddTHH:mm:ssZ");

            var handler = new Mock<HttpMessageHandler>();
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent($"""
                                                 <SOAP-ENV:Envelope xmlns:SOAP-ENV="http://schemas.xmlsoap.org/soap/envelope/"
                                                                    xmlns:SOAP-ENC="http://schemas.xmlsoap.org/soap/encoding/"
                                                                    xmlns:xsd="http://www.w3.org/2001/XMLSchema"
                                                                    xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
                                                 	<SOAP-ENV:Body>
                                                 		<eve:eventReadResp xmlns:eve="EventService.SOAP.EventRead">
                                                 			<ns18:EvtRspMsg xmlns:ns18="http://www.dhl.com/Express/CM/GenericEventRspMsg/v1">
                                                 				<Hdr Dtm="2013-10-16T11:37:39Z"
                                                 				     Srv="eventRead"
                                                 				     CorrId="">
                                                 					<Sndr AppCd="GIUS"
                                                 					      AppVer="3.0.0"
                                                 					      AppNm="GIUS">
                                                 						<GId Id="edd8b443-5da6-4a95-af0a-5253ca59852c"
                                                 						     IdTp="UUID"/>
                                                 					</Sndr>
                                                 					<Rpl AppCd="GDDS"
                                                 					     AppVer="1.0.0"
                                                 					     AppNm="GDDS"/>
                                                 				</Hdr>
                                                 				<Bd>
                                                 					<BOEvt>
                                                 						<GI CorrId="1"/>
                                                 						<ShpId>11998453155</ShpId>
                                                 						<Evt>
                                                 							<TyCd>OK</TyCd>
                                                 							<Dtm Off="+03:00">{fifteenDaysAgo}</Dtm>
                                                 							<SDtm Off="+00:00">{fifteenDaysAgo}</SDtm>
                                                 							<RCd>PS001</RCd>
                                                 							<Rmk>TAHZEEB@1705</Rmk>
                                                 							<COpsFncId>
                                                 								<OpsFncTyCd>DRT</OpsFncTyCd>
                                                 								<OpsFncId>DHW9</OpsFncId>
                                                 								<OpsFncIdAddDtEl>
                                                 									<Cd>SrvaCd</Cd>
                                                 									<Val>DOH</Val>
                                                 								</OpsFncIdAddDtEl>
                                                 								<OpsFncIdAddDtEl>
                                                 									<Cd>FcCd</Cd>
                                                 									<Val>QCO</Val>
                                                 								</OpsFncIdAddDtEl>
                                                 								<OpsFncIdAddDtEl>
                                                 									<Cd>CycCd</Cd>
                                                 									<Val>B</Val>
                                                 								</OpsFncIdAddDtEl>
                                                 							</COpsFncId>
                                                 							<CIndvId>3254</CIndvId>
                                                 							<DatElGrp Cd="CommonGrp">
                                                 								<DatEl>
                                                 									<Cd>OrgSrvaCd</Cd>
                                                 									<Val/>
                                                 								</DatEl>
                                                 								<DatEl>
                                                 									<Cd>DstSrvaCd</Cd>
                                                 									<Val>DOH</Val>
                                                 								</DatEl>
                                                 								<DatEl>
                                                 									<Cd>CtryCd</Cd>
                                                 									<Val/>
                                                 								</DatEl>
                                                 								<DatEl>
                                                 									<Cd>SignNm</Cd>
                                                 									<Val>SignNm</Val>
                                                 								</DatEl>
                                                 							</DatElGrp>
                                                 							<GI CorrId="1"/>
                                                 						</Evt>
                                                 					</BOEvt>
                                                 					<BOEvt>
                                                 						<GI CorrId="1"/>
                                                 						<ShpId>11998453155</ShpId>
                                                 						<Evt>
                                                 							<TyCd>SA</TyCd>
                                                 							<Dtm Off="+03:00">2012-04-30T14:25:00Z</Dtm>
                                                 							<SDtm Off="+00:00">2012-04-30T22:25:53Z</SDtm>
                                                 							<RCd>LABEL</RCd>
                                                 							<Rmk>TAHZEEB@1705</Rmk>
                                                 							<COpsFncId>
                                                 								<OpsFncTyCd>DRT</OpsFncTyCd>
                                                 								<OpsFncId>DHW9</OpsFncId>
                                                 								<OpsFncIdAddDtEl>
                                                 									<Cd>SrvaCd</Cd>
                                                 									<Val>DOH</Val>
                                                 								</OpsFncIdAddDtEl>
                                                 								<OpsFncIdAddDtEl>
                                                 									<Cd>FcCd</Cd>
                                                 									<Val>QCO</Val>
                                                 								</OpsFncIdAddDtEl>
                                                 								<OpsFncIdAddDtEl>
                                                 									<Cd>CycCd</Cd>
                                                 									<Val>B</Val>
                                                 								</OpsFncIdAddDtEl>
                                                 							</COpsFncId>
                                                 							<CIndvId>3254</CIndvId>
                                                 							<DatElGrp Cd="CommonGrp">
                                                 								<DatEl>
                                                 									<Cd>OrgSrvaCd</Cd>
                                                 									<Val/>
                                                 								</DatEl>
                                                 								<DatEl>
                                                 									<Cd>DstSrvaCd</Cd>
                                                 									<Val>DOH</Val>
                                                 								</DatEl>
                                                 								<DatEl>
                                                 									<Cd>CtryCd</Cd>
                                                 									<Val/>
                                                 								</DatEl>
                                                 								<DatEl>
                                                 									<Cd>SignNm</Cd>
                                                 									<Val>SignNm</Val>
                                                 								</DatEl>
                                                 							</DatElGrp>
                                                 							<GI CorrId="1"/>
                                                 						</Evt>
                                                 					</BOEvt>
                                                 				</Bd>
                                                 				<RspSt>
                                                 					<Sev>0</Sev>
                                                 					<MsgCIgd>002</MsgCIgd>
                                                 					<MsgClg/>
                                                 					<Dsc>Genius query successful</Dsc>
                                                 					<DtlDsc>Subject : Genius query successful|Description : Genius query successful</DtlDsc>
                                                 					<RpBy CmptNm="GeniusWebService.eventReadADS"/>
                                                 				</RspSt>
                                                 				<RspSt>
                                                 					<Sev>30</Sev>
                                                 					<MsgCIgd>106</MsgCIgd>
                                                 					<MsgClg/>
                                                 					<Dsc>Record(s) found but does not match query criteria</Dsc>
                                                 					<DtlDsc>Subject : Record(s) found but does not match query criteria|Description : Record(s) found but does not match query criteria</DtlDsc>
                                                 					<RpBy CmptNm="GeniusWebService.checkpointReadADS"/>
                                                 				</RspSt>
                                                 			</ns18:EvtRspMsg>
                                                 		</eve:eventReadResp>
                                                 	</SOAP-ENV:Body>
                                                 </SOAP-ENV:Envelope>

                                                 """,
                        Encoding.UTF8, "application/xml")
                });

            var httpClient = new HttpClient(handler.Object);

            var httpClientFactoryMock = new Mock<IHttpClientFactory>();
            httpClientFactoryMock
                .Setup(x => x.CreateClient(It.IsAny<string>()))
                .Returns(httpClient);

            _httpClientFactoryMock.Setup(x => x.CreateClient(It.IsAny<string>()))
                .Returns(httpClient);

            var result = await _service.GetLastShipmentStatus(trackingNumber);
            _testOutputHelper.WriteLine(result.Response);

            // Assert
            Assert.Equal(expectedStatus, result.Checkpoint);
        }

        [Fact]
        public async Task GetLastShipmentStatus_WithException_ShouldReturnEmptyString()
        {
            // Arrange
            var parameters = new Dictionary<string, string>
            {
                ["url"] = "https://api.example.com",
                ["user"] = "testUser",
                ["password"] = "testPassword"
            };

            _parameterServiceMock.Setup(x => x.GetEsbConfig())
                .ReturnsAsync(parameters);

            await _service.Initialize();

            const string trackingNumber = "123456789";

            // Act
            var result = await _service.GetLastShipmentStatus(trackingNumber);

            // Assert
            Assert.Equal("", result.Checkpoint);
        }
    }
}