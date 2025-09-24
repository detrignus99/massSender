using System;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using WTelegram;
using TL;

namespace AutoMassage
{
    public class MassSender
    {
        private WTelegram.Client? client;
        private string currentSessionName = "";
        public Action<string>? LogCallback { get; set; }

        public MassSender(string sessionName)
        {
            currentSessionName = sessionName;
        }

        public async Task StartMassSendingLoop()
        {
            try
            {
                client = new WTelegram.Client(Config);
                var me = await client.LoginUserIfNeeded();
                LogMessage($"Logged in as {me.username ?? me.first_name} (сессия: {currentSessionName})");

                // Читаем ссылку на сообщение для пересылки
                string messageLink = File.ReadAllText("message_to_forward.txt").Trim();
                LogMessage($"Пересылаем сообщение: {messageLink}");

                // Получаем информацию о сообщении для пересылки
                var (sourcePeer, messageId) = await ParseMessageLink(messageLink);
                if (sourcePeer == null)
                {
                    LogMessage("Ошибка: не удалось определить источник сообщения");
                    return;
                }

                string[] chats = File.ReadAllLines("chats.txt");

                while (true) // бесконечный цикл, пересылка раз в час
                {
                    var tasks = chats.Select(async chat =>
                    {
                        var targetPeer = await ResolvePeer(chat.Trim());
                        if (targetPeer != null)
                        {
                            await SendToChat(targetPeer, chat, sourcePeer, messageId, messageLink);
                        }
                    });

                    await Task.WhenAll(tasks); // ждём завершения отправки во все чаты

                    LogMessage("✅ Сообщение отправлено во все чаты. Ждем 1 час до следующей отправки...");
                    await Task.Delay(3600 * 1000); // пауза 1 час
                }
            }
            catch (Exception ex)
            {
                LogMessage($"❌ Критическая ошибка при рассылке: {ex.Message}");
            }
        }

        private async Task SendToChat(InputPeer targetPeer, string chatName, InputPeer sourcePeer, int messageId, string messageLink)
        {
            try
            {
                bool forwarded = false;

                try
                {
                    var history = await client!.Messages_GetHistory(sourcePeer, limit: 50);
                    Message? targetMessage = null;

                    foreach (var msg in history.Messages)
                    {
                        if (msg is Message message && message.id == messageId)
                        {
                            targetMessage = message;
                            break;
                        }
                    }

                    if (targetMessage != null)
                    {
                        long randomId = Helpers.RandomLong();

                        await client.Messages_SendMessage(
                            targetPeer,
                            targetMessage.message ?? "",
                            randomId
                        );

                        LogMessage($"✅ Сообщение отправлено в {chatName}");
                        forwarded = true;
                    }
                }
                catch (Exception ex1)
                {
                    LogMessage($"⚠️ Ошибка при отправке в {chatName}: {ex1.Message}");

                    try
                    {
                        await client!.Messages_ForwardMessages(targetPeer, new[] { messageId }, new long[0], sourcePeer);
                        LogMessage($"✅ Сообщение ПЕРЕСЛАНО (альтернативный метод) в {chatName}");
                        forwarded = true;
                    }
                    catch (Exception ex2)
                    {
                        LogMessage($"⚠️ Метод ForwardMessages не сработал для {chatName}: {ex2.Message}");

                        try
                        {
                            var history = await client.Messages_GetHistory(sourcePeer, limit: 50);
                            Message? targetMessage = null;

                            foreach (var msg in history.Messages)
                            {
                                if (msg is Message message && message.id == messageId)
                                {
                                    targetMessage = message;
                                    break;
                                }
                            }

                            if (targetMessage != null)
                            {
                                long randomId = Helpers.RandomLong();

                                await client.Messages_SendMessage(
                                    targetPeer,
                                    targetMessage.message ?? "",
                                    randomId
                                );

                                LogMessage($"✅ Сообщение отправлено как копия в {chatName}");
                                forwarded = true;
                            }
                        }
                        catch (Exception ex3)
                        {
                            LogMessage($"❌ Все методы не сработали для {chatName}: {ex3.Message}");
                        }
                    }
                }

                if (!forwarded)
                {
                    try
                    {
                        long randomId = Helpers.RandomLong();
                        await client.Messages_SendMessage(targetPeer, messageLink, randomId);
                        LogMessage($"✅ Ссылка на сообщение отправлена в {chatName}");
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"❌ Не удалось отправить сообщение в {chatName}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage($"❌ Ошибка при пересылке в {chatName}: {ex.Message}");
            }
        }

        private (string apiId, string apiHash, string phoneNumber) GetSessionConfig(string sessionName)
        {
            try
            {
                if (!File.Exists("sessions/sessions.txt"))
                {
                    LogMessage("❌ Файл sessions/sessions.txt не найден!");
                    return ("", "", "");
                }

                string[] lines = File.ReadAllLines("sessions/sessions.txt");

                foreach (string line in lines)
                {
                    string trimmedLine = line.Trim();
                    if (string.IsNullOrEmpty(trimmedLine) || trimmedLine.StartsWith("#")) continue;

                    if (trimmedLine.StartsWith(sessionName + "="))
                    {
                        string config = trimmedLine.Substring(sessionName.Length + 1);
                        string[] parts = config.Split(',');

                        if (parts.Length >= 3)
                            return (parts[0], parts[1], parts[2]);
                    }
                }

                LogMessage($"❌ Сессия '{sessionName}' не найдена в конфигурации!");
                return ("", "", "");
            }
            catch (Exception ex)
            {
                LogMessage($"❌ Ошибка при чтении конфигурации сессии: {ex.Message}");
                return ("", "", "");
            }
        }

        private string Config(string what)
        {
            var (apiId, apiHash, phoneNumber) = GetSessionConfig(currentSessionName);

            return what switch
            {
                "api_id" => apiId,
                "api_hash" => apiHash,
                "phone_number" => phoneNumber,
                "session_pathname" => $"sessions/{currentSessionName}.session",
                _ => null!
            };
        }

        private async Task<(InputPeer? peer, int messageId)> ParseMessageLink(string link)
        {
            try
            {
                if (client == null) return (null, 0);

                var uri = new Uri(link);
                var pathParts = uri.AbsolutePath.TrimStart('/').Split('/');

                if (pathParts.Length != 2)
                {
                    LogMessage("Неверный формат ссылки на сообщение");
                    return (null, 0);
                }

                string username = pathParts[0];
                if (!int.TryParse(pathParts[1], out int messageId))
                {
                    LogMessage("Неверный ID сообщения в ссылке");
                    return (null, 0);
                }

                LogMessage($"Парсинг ссылки: канал @{username}, сообщение #{messageId}");

                var peer = await client.Contacts_ResolveUsername(username);
                LogMessage($"Найден канал: {peer}");

                return (peer, messageId);
            }
            catch (Exception ex)
            {
                LogMessage($"Ошибка при парсинге ссылки: {ex.Message}");
                return (null, 0);
            }
        }

        private async Task<InputPeer?> ResolvePeer(string chat)
        {
            try
            {
                if (client == null) return null;

                if (chat.StartsWith("@"))
                {
                    return await client.Contacts_ResolveUsername(chat.TrimStart('@'));
                }

                var dialogs = await client.Messages_GetAllDialogs();
                foreach (var c in dialogs.chats.Values)
                {
                    if (c is Chat chatObj && chatObj.title == chat)
                        return new InputPeerChat(chatObj.id);
                    else if (c is Channel ch && ch.title == chat)
                        return new InputPeerChannel(ch.id, ch.access_hash);
                }

                LogMessage($"Чат {chat} не найден.");
                return null;
            }
            catch (Exception ex)
            {
                LogMessage($"Ошибка при поиске чата {chat}: {ex.Message}");
                return null;
            }
        }

        private void LogMessage(string message)
        {
            LogCallback?.Invoke(message);
        }
    }
}