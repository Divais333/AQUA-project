using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Security.Cryptography;
using System.Text;
using Database;
using GTANetworkAPI;
using LinqToDB;
using NeptuneEvo;
using NeptuneEvo.Accounts;
using NeptuneEvo.Character;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core;
using NeptuneEvo.Fractions;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using NeptuneEvo.Accounts.Autorization.Models;
using Redage.SDK;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types.Payments;

using static NeptuneEvo.Core.ReportSys;

public class MyResource : Script
{
    private static TelegramBotClient botClient;
    private static MyResource _instance;

    public static TelegramBotClient BotClient => botClient;
    public static class ChatIds
    {
        public const long DonateLogs = -4522686352; // Используйте 'L' для long
        public const long ItemLogs = -4522282925; // Замените на реальные ID чатов

        public const long ReportsChat = -4560189915; // Замените на реальные ID чатов
    }

    public enum ChatType
    {
        DonateLogs,
        ItemLogs,
        ReportsChat
    }

    public static async Task SendMessageToChat(ChatType chatType, string message, ITelegramBotClient botClient)
    {
        long chatId = chatType switch
        {
            ChatType.DonateLogs => ChatIds.DonateLogs,
            ChatType.ItemLogs => ChatIds.ItemLogs,
            ChatType.ReportsChat => ChatIds.ReportsChat,
            _ => throw new ArgumentOutOfRangeException(nameof(chatType), chatType, null)
        };

        try
        {
            await botClient.SendTextMessageAsync(chatId, message);
            Console.WriteLine($"Сообщение отправлено в чат {chatType} с ID {chatId}: {message}");
        }
        catch (ApiRequestException apiRequestException)
        {
            Console.WriteLine($"Ошибка при отправке сообщения в чат {chatId}: {apiRequestException.Message}");
        }
    }

    public static async Task SendMessageToTG(ChatType chatType, string message)
    {
        // Используем botClient из статического свойства класса
        await SendMessageToChat(chatType, message, botClient);
    }

    // [ServerEvent(Event.ResourceStart)]
    // public async void OnResourceStart()
    // {
    //     Console.WriteLine("Сервер запущен, и бот запускается..............................");

    //     string token = "7082035014:AAEIAXgIR2MOj4ff81jhXRziuu6MhNaxd2c"; // Замени на свой токен
    //     botClient = new TelegramBotClient(token);

    //     // Создаем экземпляр текущего класса, чтобы использовать нестатические методы
    //     _instance = this;

    //     // Получаем информацию о боте
    //     var me = await botClient.GetMeAsync();
    //     Console.WriteLine($"Bot {me.Username} start and ready to work.");

    //     // Настройка поллинга для обработки обновлений
    //     using CancellationTokenSource cts = new CancellationTokenSource();
    //     ReceiverOptions receiverOptions = new ReceiverOptions
    //     {
    //         AllowedUpdates = Array.Empty<UpdateType>() // получать все типы обновлений
    //     };

    //     // Запуск обработки обновлений
    //     await botClient.ReceiveAsync(HandleUpdateAsync, HandleErrorAsync, receiverOptions, cts.Token);
    // }

private async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken cancellationToken)
{
    try
    {
        Console.WriteLine($"Received update type: {update.Type}");

        if (update.Type == UpdateType.Message && update.Message != null)
        {
            if (update.Message.Text != null && update.Message.From != null)
            {
                long telegramId = update.Message.From.Id;
                Console.WriteLine($"Received text message from {update.Message.From.Username} (ID: {telegramId}): {update.Message.Text}");

                if (await ChatExistsAsync(botClient, update.Message.Chat.Id, cancellationToken))
                {
                    await HandleTelegramMessage(update.Message.Text, update.Message.From.Username, telegramId, update.Message.Chat.Id);
                }
                else
                {
                    Console.WriteLine($"Chat {update.Message.Chat.Id} does not exist or the bot was removed.");
                }
            }
            else if (update.Message.SuccessfulPayment != null)
            {
                Console.WriteLine("Received a successful payment message.");
                await HandleSuccessfulPaymentAsync(update.Message);
            }
            else
            {
                Console.WriteLine("Received a message of another type (e.g., photo, video, etc.).");
            }
        }
        else if (update.Type == UpdateType.CallbackQuery && update.CallbackQuery != null)
        {
            Console.WriteLine("Received a CallbackQuery.");
            await HandleCallbackQueryAsync(update.CallbackQuery);
        }
        else if (update.Type == UpdateType.PreCheckoutQuery && update.PreCheckoutQuery != null)
        {
            Console.WriteLine("Received a PreCheckoutQuery.");
            await HandlePreCheckoutQueryAsync(update.PreCheckoutQuery);
        }
        else
        {
            Console.WriteLine($"Received an update of another type: {update.Type}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Eroor при load update: {ex.Message}");
    }
}


private async Task HandlePreCheckoutQueryAsync(PreCheckoutQuery preCheckoutQuery)
{
    try
    {
        // Approve the pre-checkout query to allow the payment to proceed
        await botClient.AnswerPreCheckoutQueryAsync(preCheckoutQuery.Id);
        Console.WriteLine("PreCheckoutQuery approved.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error approving PreCheckoutQuery: {ex.Message}");
    }
}


private async Task HandleSuccessfulPaymentAsync(Message message)
{
    var payment = message.SuccessfulPayment;

    // Извлекаем информацию из успешного платежа
    string currency = payment.Currency; // валюта платежа
    int totalAmount = payment.TotalAmount; // сумма платежа в минимальных единицах (например, копейках для рублей)
    string invoicePayload = payment.InvoicePayload; // уникальный идентификатор заказа, заданный вами при создании заказа

    // Шаг 1: Отправка благодарности и подтверждения
    await botClient.SendTextMessageAsync(
        chatId: message.Chat.Id,
        text: $"Спасибо за оплату! На ваш аккаунт начислено {totalAmount / 100} {currency}."
    );

    // Шаг 2: Выполнение логики на основе `payload`
    if (invoicePayload == "unique-payload") // Используйте `payload` для идентификации и уникальности заказа
    {
        Console.WriteLine("Logistic lokiga for unique-payload");

        // Например, начисление бонусных Aquacoins
        var login = authorizedUsers.GetValueOrDefault(message.From.Id);
        if (!string.IsNullOrEmpty(login))
        {
            CMD_offgiveaquacoinslogin(login, totalAmount * 3 / 100, message.Chat.Id);
        }
    }
    else
    {
        Console.WriteLine("Неизвестный payload, логика обработки пропущена.");
    }
}



    public static void sendAquacoins(ExtPlayer target, int amount)
        {
            try
            {
                var targetAccountData = target.GetAccountData();
                if (targetAccountData == null) return;
                if (!target.IsCharacterData()) return;
                if (targetAccountData.Aquacoins + amount < 0) amount = 0;
                NeptuneEvo.Chars.UpdateData.Aquacoins(target, amount, msg: "Отправка AC");
           //     Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, Localization.LangFunc.GetText(Localization.LangType.Ru, Localization.DataName.ACOutcome, target.Name, amount), 3000);
                //Notify.Send(target, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.RbIncome, amount, player.Name), 3000);
                var message = ($"Администратор: TELEGRAM(BONUS) выдал игроку:{target.Name} {amount} AC");

               NAPI.Task.Run(async () =>
                {
                              await MyResource.SendMessageToTG(ChatType.DonateLogs, $"{message}");
                });
                NeptuneEvo.Players.Phone.Messages.Repository.AddSystemMessage(target, (int)NeptuneEvo.Players.Phone.Messages.Models.DefaultNumber.RedAge, Localization.LangFunc.GetText(Localization.LangType.Ru, Localization.DataName.ACIncome, amount, "TELEGRAM"), DateTime.Now);
            }
            catch (Exception e)
            {
                Console.Write($"sendAquacoins Exception: {e.ToString()}");
            }
        }

public static async Task ClaimDailyReward(string account, long userId)
{
    await using var db = new ServerBD("MainDB");

    var accountLogin = account;

    // Находим запись прогресса наград для игрока
    var rewardProgress = await db.daily_rewards_list
        .Where(item => item.account == accountLogin)
        .FirstOrDefaultAsync();

    if (rewardProgress != null)
    {
        // Проверяем, если поле telegram уже установлено в true
        if (rewardProgress.telegram)
        {
            await botClient.SendTextMessageAsync(userId, "Вы уже забирали бонус за подписку");
            return; // Завершаем метод, если telegram уже true
        }

        // Устанавливаем telegram в true и сохраняем изменения
        rewardProgress.telegram = true;
        await db.UpdateAsync(rewardProgress); // Сохраняем изменения в базе данных

        await botClient.SendTextMessageAsync(userId, "Вы успешно забрали бонус, на ваш аккаунт начислены Aquacoins");
    }
}


public static ExtPlayer GetPlayerByLogin(string login)
{
    try
    {
        login = login.ToLower();

        // Search for a player in the online players list with the matching login
        return RAGE.Entities.Players.All.Cast<ExtPlayer>()
            .FirstOrDefault(p => p.AccountData != null && p.AccountData.Login.ToLower() == login);
    }
    catch (Exception e)
    {
        Console.WriteLine($"GetPlayerByLogin Exception: {e}");
        return null;
    }
}

public static void CMD_offgiveaquacoinslogin(string login, int amount, long userId)
{
    try
    {
        // Retrieve the player by login
        ExtPlayer target = GetPlayerByLogin(login);
        Trigger.SetTask(async () =>
        {
            try
                { 
                    await using var db = new ServerBD("MainDB");

                    var accountLogin = login;

                    // Находим запись прогресса наград для игрока
                   



                        if (target != null)
                        {
                            sendAquacoins(target, amount);
                        return;
                        }
                        else
                        {
                        Trigger.SetTask(async () =>
                        {
                            try
                            {
                                await using var db = new ServerBD("MainDB"); // В отдельном потоке

                                // Найти аккаунт по логину
                                var account = await db.Accounts
                                    .Where(c => c.Login == login)
                                    .Select(c => new
                                    {
                                        c.Aquacoins,
                                        c.Login
                                    })
                                    .FirstOrDefaultAsync();

                                if (account != null)
                                {
                                    // Обновить баланс Aquacoins
                                    await db.Accounts
                                        .Where(c => c.Login == login)
                                        .Set(c => c.Aquacoins, account.Aquacoins + amount)
                                        .UpdateAsync();

                                    

                                        await botClient.SendTextMessageAsync(userId, $"Вы успешно пополнили! На ваш аккаунт начислено {amount} Aquacoins");
                                    
                                }
                                else
                                {
                                    // Отправить уведомление игроку, что аккаунт с таким логином не найден
                                    await botClient.SendTextMessageAsync(userId, "Не найден аккаунт, случилась ошибка");
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error in CMD_offgiveaquacoinslogin: {ex.Message}");
                            }
                        });
                        
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при добавлении ответа: {ex.Message}");
                }
            });
    }
    catch (Exception e)
    {
        Console.WriteLine($"CMD_offgiveaquacoinslogin Exception: {e.Message}");
    }
}

public static void CMD_offgiveaquacoinslogindaily(string login, int amount, long userId)
{
    try
    {
        // Retrieve the player by login
        ExtPlayer target = GetPlayerByLogin(login);
        Trigger.SetTask(async () =>
        {
            try
                { 
                    await using var db = new ServerBD("MainDB");

                    var accountLogin = login;

                    // Находим запись прогресса наград для игрока
                    var rewardProgress = await db.daily_rewards_list
                        .Where(item => item.account == accountLogin)
                        .FirstOrDefaultAsync();

                    if (rewardProgress != null)
                    {
                        // Проверяем, если поле telegram уже установлено в true
                        if (rewardProgress.telegram)
                        {
                            await botClient.SendTextMessageAsync(userId, "Вы уже забирали бонус за подписку");
                            return; // Завершаем метод, если telegram уже true
                        }

                        if (target != null)
                        {
                            rewardProgress.telegram = true;
                            await db.UpdateAsync(rewardProgress); // Сохраняем изменения в базе данных
                            await botClient.SendTextMessageAsync(userId, $"Вы успешно забрали бонус, на ваш аккаунт начислено {amount} Aquacoins");
                            sendAquacoins(target, amount);
                        return;
                        }
                        else
                        {
                        Trigger.SetTask(async () =>
                        {
                            try
                            {
                                await using var db = new ServerBD("MainDB"); // В отдельном потоке

                                // Найти аккаунт по логину
                                var account = await db.Accounts
                                    .Where(c => c.Login == login)
                                    .Select(c => new
                                    {
                                        c.Aquacoins,
                                        c.Login
                                    })
                                    .FirstOrDefaultAsync();

                                if (account != null)
                                {
                                    // Обновить баланс Aquacoins
                                    await db.Accounts
                                        .Where(c => c.Login == login)
                                        .Set(c => c.Aquacoins, account.Aquacoins + amount)
                                        .UpdateAsync();

                                    // Вызвать ClaimDailyReward для аккаунта
                                    if (rewardProgress != null)
                                    {
                                        // Проверяем, если поле telegram уже установлено в true
                                        if (rewardProgress.telegram)
                                        {
                                            await botClient.SendTextMessageAsync(userId, "Вы уже забирали бонус за подписку");
                                            return; // Завершаем метод, если telegram уже true
                                        }

                                        // Устанавливаем telegram в true и сохраняем изменения
                                        rewardProgress.telegram = true;
                                        await db.UpdateAsync(rewardProgress); // Сохраняем изменения в базе данных

                                        await botClient.SendTextMessageAsync(userId, $"Вы успешно забрали бонус, на ваш аккаунт начислено {amount} Aquacoins");
                                    }
                                }
                                else
                                {
                                    // Отправить уведомление игроку, что аккаунт с таким логином не найден
                                    await botClient.SendTextMessageAsync(userId, "Не найден аккаунт, случилась ошибка");
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error in CMD_offgiveaquacoinslogin: {ex.Message}");
                            }
                        });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при добавлении ответа: {ex.Message}");
                }
            });
    }
    catch (Exception e)
    {
        Console.WriteLine($"CMD_offgiveaquacoinslogin Exception: {e.Message}");
    }
}
        
                
public async Task CheckUserMembershipAndRespond(string groupUsername, long userId)
{
    try
    {
        // Проверка, является ли пользователь членом группы с указанным username
        var chatMember = await botClient.GetChatMemberAsync(groupUsername, userId);
        
        // Получаем статус пользователя
        string statusMessage;
        bool isMember = false;

        switch (chatMember.Status)
        {
            case ChatMemberStatus.Member:
                statusMessage = "Вы состоите в указанной группе! Отлично, вы подтвердили свою подписку на телеграм.";
                isMember = true;
                break;
            case ChatMemberStatus.Administrator:
                statusMessage = "Вы состоите в указанной группе как администратор! Отлично, вы подтвердили свою подписку на телеграм.";
                isMember = true;
                break;
            case ChatMemberStatus.Creator:
                statusMessage = "Вы состоите в указанной группе как создатель! Отлично, вы подтвердили свою подписку на телеграм.";
                isMember = true;
                break;
            default:
                statusMessage = "Вы не состоите в указанной группе.";
                break;
        }

        // Отправка сообщения с должностным статусом
        await botClient.SendTextMessageAsync(userId, statusMessage);

        // Если пользователь подтвержден как член группы
        if (isMember && authorizedUsers.ContainsKey(userId))
        {
            // Извлекаем логин из словаря
            string login = authorizedUsers[userId];

            // Вызываем метод для начисления Aquacoins
            CMD_offgiveaquacoinslogindaily(login, amount: 200, userId); // Задайте нужное значение amount
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error checking user membership status: {ex.Message}");
        await botClient.SendTextMessageAsync(userId, "Произошла ошибка при проверке членства в группе.");
    }
}


private static Dictionary<long, string> authorizedUsers = new Dictionary<long, string>();

private async Task HandleCallbackQueryAsync(CallbackQuery callbackQuery)
{
    try
    {
        await botClient.AnswerCallbackQueryAsync(callbackQuery.Id, "Выбор обработан.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка при обработке CallbackQuery: {ex.Message}");
    }

    string callbackData = callbackQuery.Data;
    long chatId = callbackQuery.Message.Chat.Id;
    long userId = callbackQuery.From.Id;

    // Обновленные параметры подписки с описаниями и ценами
    var subscriptionOptions = new Dictionary<string, (string Description, LabeledPrice Price)>
    {
        { "Gold Access (1 Month)", ("Цифровой доступ на 1 месяц к премиум-функциям на сервере AQUA PROJECT  (RAGEMP)", new LabeledPrice("Gold Access (1 Month)", 50000)) },
        { "Premium Access (3 Months)", ("Цифровой доступ на 3 месяца к премиум-функциям на сервере AQUA PROJECT (RAGEMP)", new LabeledPrice("Premium Access (3 Months)", 140000)) },
        { "VIP Access (6 Months)", ("Цифровой доступ на 6 месяцев к премиум-функциям на сервере AQUA PROJECT (RAGEMP)", new LabeledPrice("VIP Access (6 Months)", 270000)) }
    };

    // Проверка, авторизован ли пользователь
    if (authorizedUsers.TryGetValue(userId, out string login))
    {
        switch (callbackData)
        {
            case "option_auth":
                await SafeSendMessageAsync(chatId, $"Вы уже авторизованы как {login}.");
                break;

            case "telegram_comfirm":
                await CheckUserMembershipAndRespond("@AQUAPROJECTGTA5", userId);
                break;

            case "option_2":
                await SafeSendMessageAsync(chatId, $"Вы открыли каталог услуг. Вы авторизованы как: {login}");
                try
                {
                    // Создаём кнопки для выбора уровня доступа
                    var buttons = subscriptionOptions.Select(option =>
                        InlineKeyboardButton.WithCallbackData(option.Key, $"subscribe_{option.Key}")
                    ).ToList();

                    await SafeSendMessageAsync(
                        chatId: chatId,
                        text: "Выберите уровень доступа:",
                        replyMarkup: new InlineKeyboardMarkup(buttons)
                    );
                }
                catch (Exception ex)
                {
                    await SafeSendMessageAsync(chatId, $"Произошла ошибка при отправке сообщения: {ex.Message}");
                }
                break;

            case var callback when callback.StartsWith("subscribe_"):
                var subscriptionName = callback.Replace("subscribe_", "");
                if (subscriptionOptions.TryGetValue(subscriptionName, out var subscription))
                {
                    try
                    {
                        await botClient.SendInvoiceAsync(
                            chatId: chatId,
                            title: subscriptionName,
                            description: subscription.Description,
                            payload: $"unique-payload-{subscriptionName}", 
                            providerToken: "381764678:TEST:99490",
                            currency: "RUB",
                            prices: new List<LabeledPrice> { subscription.Price },
                            startParameter: "subscription",
                            photoUrl: "https://imgur.com/PPBNtpZ",
                            needName: true,
                            needPhoneNumber: true
                        );
                    }
                    catch (Exception ex)
                    {
                        await SafeSendMessageAsync(chatId, $"Произошла ошибка при отправке инвойса: {ex.Message}");
                    }
                }
                else
                {
                    await SafeSendMessageAsync(chatId, "Не удалось найти выбранный уровень доступа.");
                }
                break;

            default:
                await SafeSendMessageAsync(chatId, "Неизвестная опция.");
                break;
        }
    }
    else
    {
        // Уведомление для неавторизованных пользователей
        await SafeSendMessageAsync(chatId, "Вы не авторизованы. Пожалуйста, войдите, используя /auth login password.");
    }
}

// Вспомогательный метод для безопасной отправки сообщений
private async Task SafeSendMessageAsync(long chatId, string text, IReplyMarkup? replyMarkup = null, int retryCount = 3, int delayMs = 2000)
{
    for (int attempt = 1; attempt <= retryCount; attempt++)
    {
        try
        {
            await botClient.SendTextMessageAsync(chatId, text, replyMarkup: replyMarkup);
            return; // Выход, если отправка успешна
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Attempt {attempt} - Error sending a message to chat {chatId}: {ex.Message}");
            if (attempt == retryCount)
            {
                Console.WriteLine("Repetition limit reached. Message was not sent.");
            }
            else
            {
                await Task.Delay(delayMs * attempt); // Увеличиваем задержку между попытками
            }
        }
    }
}




public static async Task AlreadyAuthorizedMethod(long telegramId, string login)
{
        var keyboard = new InlineKeyboardMarkup(new[]
        {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("Хочу потвердить подписку TELEGRAM", "telegram_comfirm"),
                // InlineKeyboardButton.WithCallbackData("Каталог товаров", "option_2"),
            },
        });

        await botClient.SendTextMessageAsync(
                    chatId: telegramId,
                    text: $"Вы уже вошли в систему как {login}",
                    replyMarkup: keyboard
        );
}


// A static dictionary to store authorized users in memory

public static async Task AutorizationAccount(string loginOrEmail, string password, long telegramId)
{
    var testSpeedLoad = DateTime.Now;
    AutorizationEnum result = await InitAccount(loginOrEmail, password);
    
    if (result == AutorizationEnum.Authorized) 
    {
        Console.WriteLine("You have successfully logged in.");
        
        // Store the Telegram ID and login in the dictionary
        authorizedUsers[telegramId] = loginOrEmail;
        
        await botClient.SendTextMessageAsync(telegramId, "Наш офицальный TELEGRAM канал: https://t.me/AQUAPROJECTGTA5");

        var keyboard = new InlineKeyboardMarkup(new[]
        {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("Хочу потвердить подписку TELEGRAM", "telegram_comfirm"),
                // InlineKeyboardButton.WithCallbackData("Цифровые подписки", "option_2"),
            },
        });

        await botClient.SendTextMessageAsync(
                    chatId: telegramId,
                    text: "Вы успешно авторизовались! Пожалуйста, выберите одну из опций:",
                    replyMarkup: keyboard
                );
    }
    else if (result == AutorizationEnum.LoadingError)
    {
        Console.WriteLine("Loading error, please try again later.");
        await botClient.SendTextMessageAsync(telegramId, "Ошибка загрузки. Пожалуйста, попробуйте позже.");
    }
    else if (result == AutorizationEnum.Already)
    {
        Console.WriteLine("You are already logged in.");
        await botClient.SendTextMessageAsync(telegramId, "Вы уже авторизованы.");
    }
    else if (result == AutorizationEnum.Refused)
    {
        Console.WriteLine("Incorrect login or password.");
        await botClient.SendTextMessageAsync(telegramId, "Логин аккаунта или пароль введены неверно.");
    }
    else if (result == AutorizationEnum.SclubError)
    {
        Console.WriteLine("Social Club error.");
        await botClient.SendTextMessageAsync(telegramId, "Ошибка Social Club.");
    }
    else if (result == AutorizationEnum.Error)
    {
        Console.WriteLine("Connection error occurred.");
        await botClient.SendTextMessageAsync(telegramId, "Произошла ошибка соединения.");
    }
}



public static async Task<AutorizationEnum> InitAccount(string loginOrEmail, string password)
{
    try
    {
        loginOrEmail = loginOrEmail.ToLower();

        await using var db = new ServerBD("MainDB");

        // Проверка пользователя по логину или email
        var account = await db.Accounts
            .Where(v => (v.Login.ToLower() == loginOrEmail || v.Email.ToLower() == loginOrEmail))
            .FirstOrDefaultAsync();

        if (account == null)
        {
            Console.WriteLine("Account not found with the provided login or email.");
            return AutorizationEnum.Refused;
        }

        // Проверка пароля
        if (account.Password != password)
        {
            Console.WriteLine("Password does not match.");
            return AutorizationEnum.Refused;
        }

        // // Дополнительные проверки (например, Social Club)
        // if (Main.ServerNumber != 0 && !account.Socialclub.Equals("EXPECTED_SOCIAL_CLUB_NAME"))
        // {
        //     Console.WriteLine("Social Club mismatch.");
        //     return AutorizationEnum.SclubError;
        // }

        // // Проверка на онлайн
        // var target = NeptuneEvo.Accounts.Repository.GetPlayerToLogin(account.Login);
        // if (Main.ServerSettings.IsCheckOnlineLogin && target != null)
        // {
        //     Console.WriteLine("User is already logged in.");
        //     return AutorizationEnum.Already;
        // }

        // Если все проверки пройдены, авторизация успешна
        //Console.WriteLine("Authorization successful.");
        return AutorizationEnum.Authorized;
    }
    catch (Exception e)
    {
        Console.WriteLine($"Exception in InitAccount: {e}");
        return AutorizationEnum.Error;
    }
}




    public async Task HandleTelegramMessage(string message, string username, long userId, long chatId)
    {
        // Получите текст команды
        string[] parts = message.Split(' ');

        // Проверка, что команда верная
        if (parts.Length < 1)
        {
            await botClient.SendTextMessageAsync(chatId, "Неверный формат команды.");
            return;
        }
        Console.WriteLine($" {message} {username} {userId} {chatId}");
        string command = parts[0].TrimStart('/'); // Убираем слэш из команды
        string[] args = parts.Skip(1).ToArray(); // Получаем аргументы

        try
        {
            // Теперь используем userId для получения информации о пользователе
            var user = await botClient.GetChatMemberAsync(chatId, userId); // Получаем информацию о пользователе


            // Обрабатываем команду через CommandHandler
            await CommandHandler.HandleCommandAsync(command, args, chatId, username, userId); // Передаем username
        }
        catch (ApiRequestException apiRequestException)
        {
            // Обработка ошибок, связанных с получением информации о пользователе
            Console.WriteLine($"Ошибка при получении информации о пользователе: {apiRequestException.Message}");
            await botClient.SendTextMessageAsync(chatId, "Не удалось получить информацию о пользователе.");
        }
        catch (Exception ex)
        {
            // Общая обработка ошибок
            Console.WriteLine($"Произошла ошибка в обработке команды: {ex.Message}");
            await botClient.SendTextMessageAsync(chatId, "Произошла ошибка при обработке вашей команды.");
        }
    }


    // Метод для проверки существования чата
    private async Task<bool> ChatExistsAsync(ITelegramBotClient botClient, long chatId, CancellationToken cancellationToken)
    {
        try
        {
            var chat = await botClient.GetChatAsync(chatId, cancellationToken);
            return chat != null; // Если чат существует, вернём true
        }
        catch (ApiRequestException apiRequestException)
        {
            // Если чат недоступен (например, удалён или бот исключён), игнорируем ошибку
            if (apiRequestException.Message.Contains("Forbidden:"))
            {
                Console.WriteLine($"Ошибка доступа к чату {chatId}: {apiRequestException.Message}");
                return false; // Чат не существует или бот исключён
            }
            else
            {
                // Обработка других ошибок
                Console.WriteLine($"Произошла ошибка при проверке чата {chatId}: {apiRequestException.Message}");
                return false;
            }
        }
    }


    // Обработка ошибок
    private Task HandleErrorAsync(ITelegramBotClient botClient, Exception exception, CancellationToken cancellationToken)
    {
        var errorMessage = exception switch
        {
            ApiRequestException apiRequestException
                => $"Ошибка API: {apiRequestException.Message}",
            _ => exception.ToString()
        };

        Console.WriteLine($"Произошла ошибка: {errorMessage}");
        return Task.CompletedTask;
    }

    // Асинхронная обработка каждого обновления



    // Обработка сообщений Telegram (теперь нестатический метод)
    // public async Task HandleTelegramMessage(string message, string username, long chatId)
    // {
    //     // Получите текст команды
    //     string[] parts = message.Split(' ');

    //     // Проверка, что команда верная
    //     if (parts.Length < 1)
    //     {
    //         await botClient.SendTextMessageAsync(chatId, "Неверный формат команды.");
    //         return;
    //     }

    //     string command = parts[0].TrimStart('/'); // Убираем слэш из команды
    //     string[] args = parts.Skip(1).ToArray(); // Получаем аргументы

    //     try
    //     {
    //         // Получаем информацию о пользователе
    //         var user = await botClient.GetChatMemberAsync(chatId, chatId); // Получаем информацию о чате

    //         // Обрабатываем команду через CommandHandler
    //         await CommandHandler.HandleCommandAsync(command, args, chatId, username); // Передаем username
    //     }
    //     catch (ApiRequestException apiRequestException)
    //     {
    //         // Обработка ошибок, связанных с получением информации о пользователе
    //         Console.WriteLine($"Ошибка при получении информации о пользователе: {apiRequestException.Message}");
    //         await botClient.SendTextMessageAsync(chatId, "Не удалось получить информацию о пользователе.");
    //     }
    //     catch (Exception ex)
    //     {
    //         // Общая обработка ошибок
    //         Console.WriteLine($"Произошла ошибка в обработке команды: {ex.Message}");
    //         await botClient.SendTextMessageAsync(chatId, "Произошла ошибка при обработке вашей команды.");
    //     }
    // }



    private ExtPlayer CreateVirtualPlayer(long chatId)
    {
        // Создаем виртуальный NetHandle с фиктивным значением и типом EntityType.Player
        NetHandle virtualHandle = new NetHandle(0, EntityType.Player); // Используем тип Player для виртуального игрока

        // Создаем виртуального игрока с использованием NetHandle
        ExtPlayer virtualPlayer = new ExtPlayer(virtualHandle)
        {
            Name = $"TelegramUser_{chatId}"
        };

        // Устанавливаем уникальный UUID, используя chatId
        virtualPlayer.SetUUID((int)chatId);

        return virtualPlayer;
    }


    public class CommandHandler
    {
        private static Dictionary<string, long> TelegramAdminsByNickname = new Dictionary<string, long>
        {
            { "activitywar", -4560189915 },
            { "pawa4mo", 989680239 },
        };

        private static Dictionary<long, string> TelegramNicknamesById = new Dictionary<long, string>
        {
            { -4560189915, "GG" },
        };

        // Этот словарь связывает никнеймы с псевдонимами
        private static Dictionary<string, string> NicknamesToPseudonyms = new Dictionary<string, string>
        {
            { "activitywar", "GG" },
            { "pawa4mo", "Cobra" },
        };

        public static string GetPseudonym(string input)
        {
            // Проверяем, является ли входное значение никнеймом
            if (NicknamesToPseudonyms.TryGetValue(input, out string pseudonym))
            {
                return pseudonym; // Возвращаем псевдоним, если найден
            }

            // Проверяем, является ли входное значение Telegram ID
            if (long.TryParse(input, out long id) && TelegramNicknamesById.TryGetValue(id, out string pseudonymFromId))
            {
                return pseudonymFromId; // Возвращаем псевдоним по ID
            }

            // Если не найдено, возвращаем входное значение
            return input;
        }

        public static string HashPassword(string password)
{
    using (var sha256 = SHA256.Create())
    {
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return BitConverter.ToString(bytes).Replace("-", "").ToLower();
    }
}


        // Метод для проверки, является ли никнейм администратором
        private static bool IsAdminByNickname(string nickname)
        {
            return TelegramAdminsByNickname.ContainsKey(nickname);
        }

        public static async Task CMD_ACommand(long telegramId)
        {
            await botClient.SendTextMessageAsync(telegramId, $"acommand / kick / skick");
        }

        public static async Task HandleCommandAsync(string command, string[] args, long telegramId, string username, long userId)
        {
            // Команды, доступные для всех пользователей
            switch (command.ToLower())
            {
                case "start":
                    // Создаем инлайн-клавиатуру с кнопками
                    var keyboard = new InlineKeyboardMarkup(new[]
                    {
                        new[]
                        {
                            InlineKeyboardButton.WithCallbackData("Авторизация", "option_auth"),
                            // InlineKeyboardButton.WithCallbackData("Каталог товаров", "option_2"),
                        },
                    });

                    // Отправляем сообщение с клавиатурой
                    await botClient.SendTextMessageAsync(
                        chatId: telegramId,
                        text: "Добро пожаловать! Пожалуйста, выберите одну из опций:",
                        replyMarkup: keyboard
                    );
                    break;

                case "auth":
                    if (authorizedUsers.ContainsKey(telegramId))
                    {
                        // Пользователь уже авторизован
                        await AlreadyAuthorizedMethod(telegramId, authorizedUsers[telegramId]);
                        return;
                    }

                    // Проверка на наличие логина и пароля
                    if (args.Length < 2)
                    {
                        await botClient.SendTextMessageAsync(telegramId, "Неверный формат. Используйте: /auth <login> <password>");
                        return;
                    }

                    string loginOrEmail = args[0];
                    string password = args[1];
                    string hashedPassword = HashPassword(password);

                    // Попытка авторизации
                    await AutorizationAccount(loginOrEmail, hashedPassword, telegramId);
                    break;

                default:
                    // Проверка на административные права для остальных команд
                    if (!IsAdminByNickname(username))
                    {
                        await botClient.SendTextMessageAsync(telegramId, $"{username} не является администратором.");
                        return;
                    }

                    // Команды для администраторов
                    switch (command.ToLower())
                    {
                        case "kick":
                            if (args.Length < 2)
                            {
                                await botClient.SendTextMessageAsync(telegramId, $"Недостаточно аргументов для команды {command}");
                                return;
                            }
                            int id = int.Parse(args[0]);
                            string reason = string.Join(" ", args.Skip(1));
                            CMD_kick(id, reason, telegramId);
                            break;

                        case "skick":
                            if (args.Length < 2)
                            {
                                await botClient.SendTextMessageAsync(telegramId, $"Недостаточно аргументов для команды {command}");
                                return;
                            }
                            int silentId = int.Parse(args[0]);
                            string silentReason = string.Join(" ", args.Skip(1));
                            CMD_Skick(silentId, silentReason, telegramId);
                            break;

                        case "offhardban":
                            if (args.Length < 3)
                            {
                                await botClient.SendTextMessageAsync(telegramId, $"Недостаточно аргументов для команды {command}");
                                return;
                            }

                            string playerName = args[0];
                            int time = int.Parse(args[1]);
                            string banReason = string.Join(" ", args.Skip(2));
                            offBanPlayerTelegram(playerName, time, banReason, telegramId);
                            break;

                        case "acommand":

                         NAPI.Task.Run(async () =>
                            {
                                try
                                {
                                await CMD_ACommand(telegramId);
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Ошибка при добавлении ответа: {ex.Message}");
                                }
                            });
                            break;
                        case "unhardban":
                            if (args.Length < 1)
                            {
                                await botClient.SendTextMessageAsync(telegramId, $"Недостаточно аргументов для команды {command}");
                                return;
                            }

                            string playerNameToUnban = args[0];
                            unhardbanPlayer(telegramId, playerNameToUnban);
                            break;

                        case "unban":
                            if (args.Length < 1)
                            {
                                await botClient.SendTextMessageAsync(telegramId, $"Недостаточно аргументов для команды {command}");
                                return;
                            }

                            string playerNameToUnban1 = args[0];
                            unbanPlayer(telegramId, playerNameToUnban1);
                            break;

                        case "restartserver1":
                            stopServer(telegramId);
                            break;

                        case "addanswer":
                            if (args.Length < 2)
                            {
                                await botClient.SendTextMessageAsync(telegramId, $"Недостаточно аргументов для команды {command}. Формат: /addanswer <ID отчета> <ответ>");
                                return;
                            }

                            if (!int.TryParse(args[0], out int repID))
                            {
                                await botClient.SendTextMessageAsync(telegramId, $"Неправильный формат ID отчета: {args[0]}");
                                return;
                            }

                            string response = string.Join(" ", args.Skip(1));
                            NAPI.Task.Run(async () =>
                            {
                                try
                                {
                                    await MyResource.AddAnswer(repID, response, telegramId);
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Ошибка при добавлении ответа: {ex.Message}");
                                }
                            });
                            break;

                        case "arank":
                            if (args.Length < 2)
                            {
                                await botClient.SendTextMessageAsync(telegramId, $"Недостаточно аргументов для команды {command}");
                                return;
                            }

                            if (!int.TryParse(args[0], out int silentId2))
                            {
                                await botClient.SendTextMessageAsync(telegramId, $"Неверный формат ID: {args[0]}");
                                return;
                            }

                            if (!int.TryParse(args[1], out int silentRank2))
                            {
                                await botClient.SendTextMessageAsync(telegramId, $"Неверный формат ранга: {args[1]}");
                                return;
                            }

                            CMD_setAdminRank(silentId2, silentRank2, telegramId);
                            break;

                        default:
                            await botClient.SendTextMessageAsync(telegramId, $"Неизвестная команда {command}. Используйте /acommand для списка команд.");
                            break;
                    }
            break;
    }
}

        //CMD_setAdminRank

        public static void offBanPlayerTelegram(string name, int time, string reason, long telegramId, bool isHard = false)
        {
            Console.WriteLine($"string {name}, int {time}, string {reason}, bool {isHard}");
            ExtPlayer target = (ExtPlayer)NAPI.Player.GetPlayerFromName(name);
            string pseudonym = GetPseudonym(telegramId.ToString());
            string prefix = "";
            if (isHard)
                prefix = "хард";

            string[] split = name.Split("_");

            Trigger.SetTask(async () =>
            {
                try
                {
                    await using var db = new ServerBD("MainDB"); // В отдельном потоке

                    var targetCharacter = await db.Characters
                        .Select(v => new
                        {
                            v.Uuid,
                            v.Firstname,
                            v.Lastname,
                            v.Adminlvl,
                        })
                        .Where(c => c.Firstname == split[0] && c.Lastname == split[1])
                        .FirstOrDefaultAsync();

                    Banneds ban = null;

                    if (targetCharacter != null)
                        ban = await Ban.GetBanToUUID(db, targetCharacter.Uuid);

                    NAPI.Task.Run(() =>
                    {
                        try
                        {
                            if (targetCharacter == null)
                            {
                                Console.WriteLine($"Не найден игрок");
                                NAPI.Task.Run(async () =>
                                {
                                    await botClient.SendTextMessageAsync(telegramId, $"Неверный никнейм.");
                                });
                                return; // Если игрок не найден, выходим из метода
                            }

                            string login = Main.GetLoginFromUUID(targetCharacter.Uuid);

                            if (ban != null)
                            {
                                string hard = (ban.Ishard > 0) ? "хард " : "";
                                Console.WriteLine("Игрок уже в бане");
                                NAPI.Task.Run(async () =>
                                {
                                    await botClient.SendTextMessageAsync(telegramId, $"Игрок уже в бане.");
                                });
                                return;
                            }

                            DateTime unbanTime = (time >= 3650) ? DateTime.MaxValue : DateTime.Now.AddDays(time);

                            if (isHard)
                            {
                                if (time >= 3650)
                                    Trigger.SendPunishment($"{CommandsAccess.AdminPrefix}{pseudonym} выдал пожизненный банхаммер игроку {name} в оффлайне. Причина: {reason}", target);
                                else
                                    Trigger.SendPunishment($"{CommandsAccess.AdminPrefix}{pseudonym} выдал банхаммер игроку {name} в оффлайне на {time} дней. Причина: {reason}", target);
                            }
                            else
                            {
                                if (time >= 3650)
                                    Trigger.SendPunishment($"{CommandsAccess.AdminPrefix}{pseudonym} заблокировал персонажа {name} в оффлайне навсегда. Причина: {reason}");
                                else
                                    Trigger.SendPunishment($"{CommandsAccess.AdminPrefix}{pseudonym} заблокировал персонажа {name} в оффлайне на {time} дней. Причина: {reason}");
                            }

                            string login1 = Main.GetLoginFromUUID(targetCharacter.Uuid);
                            Ban.OfflineBanToNickName(name, unbanTime, isHard, reason, pseudonym);
                            NAPI.Task.Run(async () =>
                            {
                                await botClient.SendTextMessageAsync(telegramId, $"Вы успешно заблокировали игрока: {target.Name}");
                            });
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ошибка в потоке: {ex.Message}");
                        }
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка в основном потоке: {ex.Message}");
                }
            });
        }

        public static void CMD_kick(int id, string reason, long telegramId)
        {
            kickPlayerTelegram(Main.GetPlayerByIDv2(id), reason, false, telegramId);
        }

        public static void CMD_Skick(int id, string reason, long telegramId)
        {
            // Проверка, является ли Telegram ID администратором
            kickPlayerTelegram(Main.GetPlayerByIDv2(id), reason, true, telegramId);
        }



        public static void kickPlayerTelegram(ExtPlayer target, string reason, bool isSilence, long telegramId)
        {
            var targetCharacterData = target.GetCharacterData();

            if (targetCharacterData == null)
            {
                NAPI.Task.Run(async () =>
                {
                    await botClient.SendTextMessageAsync(telegramId, $"Целевой игрок не найден.");
                    Console.WriteLine("Целевой игрок не найден.");
                });


                return;
            }
            string pseudonym = GetPseudonym(telegramId.ToString());

            // Формируем сообщение
            string message = $"!{{#FFB833}}[A] {pseudonym} кикнул игрока {target.Name}({target.Value}) без лишнего шума.";
            if (!isSilence)
            {
                Trigger.SendPunishment($"{CommandsAccess.AdminPrefix}{pseudonym} кикнул игрока {target.Name}({target.Value}). Причина: {reason}", target);
                GameLog.Admin($"{pseudonym}", $"kickPlayer({reason})", $"{target.Name}");
            }
            else
            {
                Trigger.SendToAdmins(1, $"!{{#FFB833}}[A] {pseudonym} кикнул игрока {target.Name}({target.Value}) без лишнего шума.");
                GameLog.Admin($"{pseudonym}", $"skickPlayer", $"{target.Name}");
            }

            NAPI.Task.Run(async () =>
            {
                await botClient.SendTextMessageAsync(telegramId, $"игрок {target.Name} был кикнут .");
            });

            NAPI.Player.KickPlayer(target, reason);
        }
    }

    public static void unhardbanPlayer(long telegramId, string name)
    {
        string pseudonym = CommandHandler.GetPseudonym(telegramId.ToString());

        if (!Main.PlayerNames.Values.Contains(name))
        {
            //    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Такого имени нет!", 3000);
            NAPI.Task.Run(() =>
            {

                {
                    botClient.SendTextMessageAsync(telegramId, $"Такого никнейма: {name} нет!");
                    //  Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "С игрока снят хардбан!", 3000);
                }

            });
            return;
        }

        Trigger.SetTask(async () =>
        {

            {
                var isBan = await Ban.PardonHard(name); //var isBan = await Ban.Pardon(name);
                if (!isBan)
                {
                    //     Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"{name} не находится в бане!", 3000);
                    NAPI.Task.Run(() =>
                    {

                        {
                            botClient.SendTextMessageAsync(telegramId, $"Игрок {name} не находиться в бане");
                            //  Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "С игрока снят хардбан!", 3000);
                        }

                    });
                    return;
                }

                NAPI.Task.Run(() =>
                {

                    {
                        Trigger.SendToAdmins(1, $"~r~[A] {pseudonym} ({pseudonym}) снял хардбан {name}");
                        botClient.SendTextMessageAsync(telegramId, $"Игрок {name} был разблокирован.");
                        //  Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "С игрока снят хардбан!", 3000);
                    }

                });

            }

        });
    }

    public static void unbanPlayer(long telegramId, string name)
    {
        string pseudonym = CommandHandler.GetPseudonym(telegramId.ToString());

        if (!Main.PlayerNames.Values.Contains(name))
        {
            //    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Такого имени нет!", 3000);
            NAPI.Task.Run(() =>
            {

                {
                    botClient.SendTextMessageAsync(telegramId, $"Такого никнейма: {name} нет!");
                    //  Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "С игрока снят хардбан!", 3000);
                }

            });
            return;
        }

        Trigger.SetTask(async () =>
        {

            {
                var isBan = await Ban.Pardon(name); //var isBan = await Ban.Pardon(name);
                if (!isBan)
                {
                    NAPI.Task.Run(() =>
                    {

                        {
                            botClient.SendTextMessageAsync(telegramId, $"Игрок: {name} ненаходиться в бане!");
                            //  Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "С игрока снят хардбан!", 3000);
                        }

                    });
                    return;
                }

                NAPI.Task.Run(() =>
                {

                    {
                        Trigger.SendToAdmins(1, $"~r~[A] {pseudonym} ({pseudonym}) снял хардбан {name}");
                        botClient.SendTextMessageAsync(telegramId, $"Игрок {name} был разблокирован.");
                        //  Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "С игрока снят хардбан!", 3000);
                    }

                });

            }

        });
    }

    private static async Task AddAnswer(int repID, string response, long telegramId)
    {
        //  var sessionData = player.GetSessionData();
        //   if (sessionData == null) return;
        //   var characterData = player.GetCharacterData();
        //    if (characterData == null) return;
        string pseudonym = CommandHandler.GetPseudonym(telegramId.ToString());
        response = Main.BlockSymbols(response);
        // if (characterData.AdminLVL < Main.ServerSettings.MinAdminLvlReport) return;
        if (!Reports.ContainsKey(repID)) return;
        if (response.Length >= 300)
        {
            //  ReportTake(player, repID);
            await MyResource.SendMessageToTG(ChatType.ReportsChat, $"Больше 299 символов, максимальное количество символо в ответе:299");
            return;
        }
        DateTime now = DateTime.Now;
        ExtPlayer target = (ExtPlayer)NAPI.Player.GetPlayerFromName(Reports[repID].Author);
        if (!target.IsCharacterData()) await MyResource.SendMessageToTG(ChatType.ReportsChat, $"Игрок вышел из сервера, репорт закрыт.");
        else
        {
            Trigger.SendChatMessage(target, $"~o~Ваш вопрос: {Reports[repID].Question}");
            Trigger.SendChatMessage(target, $"{ChatColors.Report}Администратор {pseudonym} ({"127"}): {response}");
            TimeSpan responsetime = Reports[repID].OpenedDate - now;
            //Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"Ответ от {player.Name}: {response}", 7000);
            EventSys.SendCoolMsg(target, "Ответ на репорт", $"{pseudonym}", $"{response}", "", 10000);
            Trigger.ClientEvent(target, "StartDangerButtonSound_client", "sounds/icq.mp3");

            Trigger.SendToAdmins(Main.ServerSettings.MinAdminLvlReport, $"{ChatColors.Report}[A][{responsetime.ToString("mm\\:ss")}] {pseudonym}({"127"}) для {target.Name}({target.Value}): {response}");
        }

        Trigger.SetTask(async () =>
        {
            try
            {
                await using var db = new ServerBD("MainDB");//В отдельном потоке

                await db.Questions
                    .Where(v => v.ID == repID)
                    .Set(v => v.Respondent, pseudonym)
                    .Set(v => v.Response, response)
                    .Set(v => v.Status, (sbyte)1)
                    .Set(v => v.Closed, now)
                    .UpdateAsync();
            }
            catch (Exception e)
            {
                NeptuneEvo.Debugs.Repository.Exception(e);
            }
        });

        Remove(repID);

        await MyResource.SendMessageToTG(ChatType.ReportsChat, $"Ответ на репорт:{repID} успешно отрпавлен на сервер!");
    }

    private static void Remove(int ID_, ExtPlayer someone = null, bool force = false)
    {
        try
        {
            if (someone == null)
            {
                foreach (ExtPlayer foreachPlayer in Main.AllAdminsOnline)
                {
                    try
                    {
                        var foreachCharacterData = foreachPlayer.GetCharacterData();
                        if (foreachCharacterData == null) continue;
                        if (foreachCharacterData.AdminLVL < Main.ServerSettings.MinAdminLvlReport) continue;
                        Trigger.ClientEvent(foreachPlayer, "delreport", ID_);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Remove Foreach Exception: {e.ToString()}");
                    }
                }
                if (Reports.ContainsKey(ID_)) Reports.Remove(ID_);
            }
            else
            {
                var someoneCharacterData = someone.GetCharacterData();
                if (someoneCharacterData == null) return;
                if (someoneCharacterData.AdminLVL < Main.ServerSettings.MinAdminLvlReport) return;
                Trigger.ClientEvent(someone, "delreport", ID_);
                if (force && Reports.ContainsKey(ID_)) Reports.Remove(ID_);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Remove Exception: {e.ToString()}");
        }
    }

    public static void stopServer(long telegramId)
    {
        try
        {

            NAPI.Task.Run(() =>
            {

                {
                    botClient.SendTextMessageAsync(telegramId, $"Рестарт сервера");
                    Admin.stopServer("Админ", "Происходит плановая перезагрузка сервера!");
                    //  Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "С игрока снят хардбан!", 3000);
                }

            });
        }
        catch (Exception e)
        {
            Console.Write($"stopServer Exception: {e.ToString()}");
        }
    }

    public static void CMD_setAdminRank(int id, int rank, long telegramId)
    {
        try
        {
            setPlayerAdminRank(Main.GetPlayerByID(id), rank, telegramId);
        }
        catch (Exception e)
        {
            Console.Write($"CMD_setAdminRank Exception: {e.ToString()}");
        }
    }

    public static void setPlayerAdminRank(ExtPlayer target, int rank, long telegramId)
    {
        try
        {
            string pseudonym = CommandHandler.GetPseudonym(telegramId.ToString());
            //if (!CommandsAccess.CanUseCmd(player, AdminCommands.Arank)) return;

            //var characterData = player.GetCharacterData();

            //  if (characterData == null) return;
            // if (player == target)
            //  {
            //      Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не можете установить себе ранг", 3000);
            //       return;
            //    }

            var targetCharacterData = target.GetCharacterData();

            if (targetCharacterData == null) return;
            if (targetCharacterData.AdminLVL < 1)
            {
                NAPI.Task.Run(() =>
                {
                    botClient.SendTextMessageAsync(telegramId, $"Игрок {target.Name} не являеться администратором");
                });
                return;
            }
            //  if (targetCharacterData.AdminLVL >= characterData.AdminLVL)
            //     {
            //         Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не можете изменить уровень прав у этого администратора", 3000);
            //        return;
            //    }
            //   if (rank < 1 || rank >= characterData.AdminLVL)
            //   {
            //      Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Невозможно выдать такой ранг", 3000);
            //      return;
            //   }
            //  Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы выдали игроку {target.Name} {rank} уровень админ. прав", 3000);
            Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"{pseudonym} выдал Вам {rank} уровень админ. прав", 3000);
            Admin.AdminsLog(127, $"{pseudonym} ({127}) выдал {target.Name} {rank} уровень админ. прав", 1, "#FFB833", false);
            targetCharacterData.AdminLVL = rank;
            target.SetSharedData("ALVL", rank);
            NeptuneEvo.Character.Save.Repository.SaveAdminLvl(targetCharacterData.UUID, rank);
            GameLog.Admin($"{pseudonym}", $"setAdminRank({rank})", $"{target.Name}");

            Trigger.ClientEvent(target, "client.charStore.ALVL", targetCharacterData.AdminLVL);
            NAPI.Task.Run(() =>
            {
                botClient.SendTextMessageAsync(telegramId, $"Игрок {target.Name} был повышен до {rank} уровня администратора");
            });
        }
        catch (Exception e)
        {
            Console.Write($"setPlayerAdminRank Exception: {e.ToString()}");
        }
    }

}






