using System.CommandLine;

namespace TelegramCliBot.Commands;
public class EchoCommand : Command
{
    public EchoCommand() : base("echo", "回傳輸入的文字")
    {
        var echoArg = new Argument<string[]>("text")
        {
            Description = "要回傳的文字",
            Arity = ArgumentArity.ZeroOrMore
        };
        Arguments.Add(echoArg);
        this.SetAction(pr =>
            pr.InvocationConfiguration.Output.WriteLine(string.Join(" ", pr.GetValue(echoArg) ?? Array.Empty<string>())));
    }
}