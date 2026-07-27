using Discord;
using Discord.WebSocket;
using System;
using System.Threading.Tasks;
using KeyBotDiscord.Commands;

class Program
{
    private DiscordSocketClient _client;
    private KeyCommands keyCommands;

    static void Main(string[] args)
        => new Program().MainAsync().GetAwaiter().GetResult();

    public async Task MainAsync()
    {
        _client = new DiscordSocketClient();
        keyCommands = new KeyCommands();

        _client.Log += Log;
        _client.MessageReceived += MessageReceived;

        string token = Environment.GetEnvironmentVariable("DISCORD_TOKEN");

        await _client.LoginAsync(TokenType.Bot, token);
        await _client.StartAsync();

        await Task.Delay(-1);
    }

    private Task Log(LogMessage msg)
    {
        Console.WriteLine(msg.ToString());
        return Task.CompletedTask;
    }

    private async Task MessageReceived(SocketMessage message)
    {
        if (message.Author.IsBot)
            return;

        await keyCommands.HandleMessage(message);

        if (message.Content == "!ping")
        {
            await message.Channel.SendMessageAsync("Pong! 🏓");
        }
    }
}