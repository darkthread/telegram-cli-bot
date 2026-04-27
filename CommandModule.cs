using System;
using System.Collections.Generic;
using System.CommandLine;
using System.Linq;
using System.Threading.Tasks;

namespace TelegramCliBot
{
    public class CommandModule
    {
        RootCommand root;

        // per-invocation 輸出目標（AsyncLocal 讓並發呼叫各自獨立）
        static readonly AsyncLocal<System.IO.TextWriter?> _out = new();
        static void Write(string s) => (_out.Value ?? Console.Out).WriteLine(s);

        public CommandModule()
        {

            root = new RootCommand("Telegram CLI Bot — Telegram CLI 工具");

            // ── echo ──
            var echoArg = new Argument<string[]>("text")
            {
                Description = "要回傳的文字",
                Arity = ArgumentArity.ZeroOrMore
            };
            var echoCmd = new Command("echo", "回傳輸入的文字") { echoArg };
            echoCmd.SetAction(pr =>
                Write(string.Join(" ", pr.GetValue(echoArg) ?? Array.Empty<string>())));
            root.Subcommands.Add(echoCmd);

            // ── date ──
            var fmtOpt = new Option<string?>("--format", "-f")
            {
                Description = "日期格式字串（預設：yyyy-MM-dd HH:mm:ss）"
            };
            var dateCmd = new Command("date", "顯示目前日期時間") { fmtOpt };
            dateCmd.SetAction(pr =>
                Write(DateTime.Now.ToString(pr.GetValue(fmtOpt) ?? "yyyy-MM-dd HH:mm:ss")));
            root.Subcommands.Add(dateCmd);
        }

        // ── POSIX-like 分詞：支援單引號與雙引號 ──────────────────────────────────────
        static string[] SplitArgs(string text)
        {
            var args = new List<string>();
            var buf = new System.Text.StringBuilder();
            char? quote = null;

            foreach (char c in text)
            {
                if (quote is not null)
                {
                    if (c == quote) quote = null;
                    else buf.Append(c);
                }
                else if (c is '"' or '\'')
                {
                    quote = c;
                }
                else if (c is ' ' or '\t')
                {
                    if (buf.Length > 0) { args.Add(buf.ToString()); buf.Clear(); }
                }
                else
                {
                    buf.Append(c);
                }
            }
            if (buf.Length > 0) args.Add(buf.ToString());
            return args.ToArray();
        }

        public string ParseAndInvoke(string commandText)
        {
            var args = SplitArgs(commandText);
            var sw = new System.IO.StringWriter();
            _out.Value = sw;   // action closure 內的 Write() 會寫到這裡
            try
            {
                var config = new InvocationConfiguration { Output = sw, Error = sw };
                root.Parse(args).Invoke(config);   // 內建 help/error 也導向 sw
            }
            finally
            {
                _out.Value = null;
            }
            return sw.ToString().TrimEnd();
        }
    }
}