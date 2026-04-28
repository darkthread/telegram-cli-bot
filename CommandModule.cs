using System;
using System.Collections.Generic;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.Linq;
using System.Threading.Tasks;
using TelegramCliBot.Commands;

namespace TelegramCliBot
{
    public class CommandModule
    {
        RootCommand root;

        public CommandModule()
        {
            root = new RootCommand("Telegram CLI Bot — Telegram CLI 工具");
            root.Subcommands.Add(new EchoCommand());
            root.Subcommands.Add(new DateCommand());
            root.Subcommands.Add(new WhatsMyIpCommand());
        }

        // POSIX-like 分詞：支援單引號與雙引號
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
            // 第一個字元自動轉小寫（/Echo Hello → echo Hello），Telegram 輸入指令時不必在意大小寫
            if (!string.IsNullOrEmpty(commandText) && char.IsUpper(commandText[0]))
            {
                commandText = char.ToLower(commandText[0]) + commandText[1..];
            }

            //var args = CommandLineParser.SplitCommandLine(commandText).ToArray();
            // SplitCommandLine 只支援雙引號，要通吃單引號改用自訂 SplitArgs
            var args = SplitArgs(commandText);

            var sw = new System.IO.StringWriter();
            var config = new InvocationConfiguration { Output = sw, Error = sw };
            root.Parse(args).Invoke(config);
            return sw.ToString().TrimEnd();
        }
    }
}