using System.Text;
using NLog;
using NLog.Layouts;
using NLog.Layouts.ClefJsonLayout;
using NzbDrone.Common.EnvironmentInfo;

namespace NzbDrone.Common.Instrumentation;

public class CleansingClefLogLayout : CompactJsonLayout
{
    public CleansingClefLogLayout()
    {
        // The logger name is in the standard console and file layouts, CompactJsonLayout does not include it
        Attributes.Add(new JsonAttribute("SourceContext", "${logger}"));
    }

    protected override void RenderFormattedMessage(LogEventInfo logEvent, StringBuilder target)
    {
        if (!RuntimeInfo.IsProduction)
        {
            base.RenderFormattedMessage(logEvent, target);

            return;
        }

        var result = CleanseLogMessage.Cleanse(logEvent, RenderUncleansed);
        target.Append(result);
    }

    private string RenderUncleansed(LogEventInfo logEvent)
    {
        var builder = new StringBuilder();
        base.RenderFormattedMessage(logEvent, builder);

        return builder.ToString();
    }
}
