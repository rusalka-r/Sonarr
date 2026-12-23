using FluentAssertions;
using NLog;
using NUnit.Framework;
using NzbDrone.Common.Instrumentation;

namespace NzbDrone.Common.Test.InstrumentationTests
{
    [TestFixture]
    public class CleansingClefLogLayoutFixture
    {
        [Test]
        public void should_include_logger_name_as_source_context()
        {
            var layout = new CleansingClefLogLayout();
            var logEvent = LogEventInfo.Create(LogLevel.Info, "DownloadService", "Report sent to SABnzbd");

            var result = layout.Render(logEvent);

            result.Should().Contain(@"""SourceContext"":""DownloadService""");
            result.Should().Contain(@"""@m"":""Report sent to SABnzbd""");
        }
    }
}
