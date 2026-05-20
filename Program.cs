using Microsoft.EntityFrameworkCore;
using SecurityBot.Data;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using SecurityBot.Model;
using SecurityBot.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

var botToken = builder.Configuration["Telegram:BotToken"];

var botClient = new TelegramBotClient(botToken!);

var me = await botClient.GetMe();
Console.WriteLine($"Bot Connected: @{me.Username}");
using var cts = new CancellationTokenSource();

botClient.StartReceiving(
    updateHandler: HandleUpdateAsync,
    errorHandler: HandleErrorAsync,
    receiverOptions: new ReceiverOptions
    {
        AllowedUpdates = { }
    },
    cancellationToken: cts.Token
);

Console.WriteLine("Security Bot Running...");

app.Run();

async Task HandleUpdateAsync(
    ITelegramBotClient botClient,
    Update update,
    CancellationToken cancellationToken)
{
    Console.WriteLine("UPDATE RECEIVED");
    if (update.Message is null)
        return;

    var messageText =
    update.Message.Text ??
    update.Message.Caption ??
    "";

    Console.WriteLine(
        $"{update.Message.From?.Username}: {messageText}");

    int riskScore =
        MessageSecurityAnalyzer.CalculateRiskScore(messageText);

    Console.WriteLine($"Risk Score: {riskScore}");

    // Suspicious threshold
    if (riskScore >= 30)
    {
        using var scope = app.Services.CreateScope();

        var db =
            scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var incident = new SecurityIncident
        {
            UserId = update.Message.From!.Id,
            Username = update.Message.From.Username ?? "",
            Message = messageText,
            RiskScore = riskScore,
            ActionTaken = "Flagged"
        };

        db.SecurityIncidents.Add(incident);

        await db.SaveChangesAsync();

        // Delete suspicious message
        try
        {
            await botClient.DeleteMessage(
                update.Message.Chat.Id,
                update.Message.MessageId,
                cancellationToken);
        }
        catch (Exception ex)
        {
            Console.WriteLine("DELETE FAILED:");
            Console.WriteLine(ex.Message);
        }

        // Warn group
        await botClient.SendMessage(
            update.Message.Chat.Id,
            $"⚠ Suspicious message removed from @{incident.Username}",
            cancellationToken: cancellationToken);
    }
}

Task HandleErrorAsync(
    ITelegramBotClient botClient,
    Exception exception,
    CancellationToken cancellationToken)
{
    Console.WriteLine(exception.ToString());

    return Task.CompletedTask;
}