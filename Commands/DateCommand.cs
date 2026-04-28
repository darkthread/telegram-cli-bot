using System.CommandLine;

namespace TelegramCliBot.Commands;
public class DateCommand : Command
{
    public DateCommand() : base("date", "顯示目前日期時間")
    {
        var fmtOpt = new Option<string?>("--format", "-f")
        {
            Description = "日期格式字串（預設：yyyy-MM-dd HH:mm:ss）"
        };
        Options.Add(fmtOpt);
        this.SetAction(pr =>
            pr.InvocationConfiguration.Output.WriteLine(DateTime.Now.ToString(pr.GetValue(fmtOpt) ?? "yyyy-MM-dd HH:mm:ss")));
    }
}
