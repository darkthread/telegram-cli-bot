using System.CommandLine;

namespace TelegramCliBot.Commands;
public class WhatsMyIpCommand : Command
{
    static HttpClient httpClient = new ();

    public WhatsMyIpCommand() : base("ip", "顯示寬頻對外之公共 IP 位址")
    {
        this.SetAction(pr =>
        {
            try
            {
                string ip = httpClient.GetStringAsync("https://icanhazip.com").Result;
                pr.InvocationConfiguration.Output.WriteLine($"對外 IP 位址 = {ip}");
            }
            catch (Exception ex)
            {
                pr.InvocationConfiguration.Output.WriteLine($"無法取得 IP 位址：{ex.Message}");
            }
        });
    }
}