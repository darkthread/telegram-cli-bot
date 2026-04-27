using System.CommandLine;
using TelegramCliBot;
using Telegram.Bot;

DotNetEnv.Env.Load();

// 確保 stdout 在非 TTY 環境（如 Docker）下不緩衝，讓 docker compose logs 能即時看到輸出
Console.OutputEncoding = System.Text.Encoding.UTF8;
var stdout = new System.IO.StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true };
Console.SetOut(stdout);

var token = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN") ??
    throw new InvalidOperationException("請設定環境變數 TELEGRAM_BOT_TOKEN");
var bot = new TelegramBotClient(token);
using var cts = new CancellationTokenSource();

var cmdModule = new CommandModule();

// Console.Out 全域共享，使用 SemaphoreSlim 確保依序一次一個執行
var cliLock = new SemaphoreSlim(1, 1);

bot.OnMessage += async (msg, type) =>
{
    if (msg.Text is null) return;
    Console.WriteLine($"[{msg.Chat.Id}] {msg.Chat.FirstName}: {msg.Text}");

    // 移除 Telegram 指令前置 '/'（/echo hello → echo hello）
    var text = msg.Text.TrimStart();
    if (text.StartsWith('/')) text = text[1..];

    string reply;
    try
    {
        reply = cmdModule.ParseAndInvoke(text);
        if (string.IsNullOrWhiteSpace(reply)) reply = "(無輸出)";
    }
    catch (Exception ex)
    {
        reply = $"❌ 錯誤：{ex.Message}";
    }
    await bot.SendMessage(chatId: msg.Chat.Id, text: reply, cancellationToken: cts.Token);
};

bot.OnError += async (ex, _) =>
{
    Console.WriteLine($"發生錯誤：{ex.Message}");
    await Task.CompletedTask;
};

Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
AppDomain.CurrentDomain.ProcessExit += (_, _) => cts.Cancel();

var me = await bot.GetMe();
Console.WriteLine($"機器人 @{me.Username} 已啟動，等待指令中…");
Console.WriteLine("傳送 -h 或 --help 查看可用指令。");
try { await Task.Delay(Timeout.Infinite, cts.Token); } catch (TaskCanceledException) { }
Console.WriteLine("機器人已停止。");


