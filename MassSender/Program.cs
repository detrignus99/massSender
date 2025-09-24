using System;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using WTelegram;
using TL;
using System.Collections.Generic;

namespace AutoMassage
{
    class Program
    {
        static string currentSessionName = "";

        static async Task Main()
        {
            try
            {
                LoadActiveSession();

                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("🚀 Автоматический запуск рассылки...");
                Console.ResetColor();

                await StartMassSendingLoop();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Критическая ошибка: {ex.Message}");
                Console.ResetColor();
            }
        }

        // static void ShowWelcomeScreen()
        // {
        //     Console.ForegroundColor = ConsoleColor.Cyan;
        //     Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        //     Console.WriteLine("║                    📱 AutoMessage                             ║");
        //     Console.WriteLine("║              Telegram Mass Sender v2.0                       ║");
        //     Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        //     Console.ResetColor();
        //     Console.WriteLine();
        // } 

        // static void ShowMainMenu()
        // {
        //     Console.ForegroundColor = ConsoleColor.Yellow;
        //     Console.WriteLine("📋 ГЛАВНОЕ МЕНЮ");
        //     Console.ResetColor();
        //     Console.WriteLine();
        //     Console.WriteLine("1. 🚀 Начать рассылку (раз в час)");
        //     Console.WriteLine("2. 🔄 Сменить сессию");
        //     Console.WriteLine("3. 📱 Информация о текущей сессии");
        //     Console.WriteLine("4. 📨 Информация о сообщении");
        //     Console.WriteLine("5. 👥 Список чатов для рассылки");
        //     Console.WriteLine("0. ❌ Выход");
        //     Console.WriteLine();
        //     Console.Write("Выберите действие: ");
        // }

        static async Task StartMassSendingLoop()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("🚀 ЗАПУСК РАССЫЛКИ");
            Console.ResetColor();
            Console.WriteLine();

            try
            {
                LoadActiveSession();

                var massSender = new MassSender(currentSessionName);
                massSender.LogCallback = (message) =>
                {
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
                };

                Console.WriteLine($"📱 Используется сессия: {currentSessionName}");
                Console.WriteLine("⏳ Начинаем рассылку...");
                Console.WriteLine();

                // Вызов нового метода, который рассылает всем чатам раз в час
                await massSender.StartMassSendingLoop();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Критическая ошибка: {ex.Message}");
                Console.ResetColor();
            }
        }

        // static void ChangeSession()
        // {
        //     Console.Clear();
        //     Console.ForegroundColor = ConsoleColor.Blue;
        //     Console.WriteLine("🔄 СМЕНА СЕССИИ");
        //     Console.ResetColor();
        //     Console.WriteLine();

        //     try
        //     {
        //         if (!File.Exists("sessions/sessions.txt"))
        //         {
        //             Console.WriteLine("❌ Файл sessions/sessions.txt не найден!");
        //             return;
        //         }

        //         string[] lines = File.ReadAllLines("sessions/sessions.txt");
        //         var sessions = new List<string>();

        //         Console.WriteLine("📋 Доступные сессии:");
        //         int index = 1;
        //         foreach (string line in lines)
        //         {
        //             string trimmedLine = line.Trim();
        //             if (!string.IsNullOrEmpty(trimmedLine) && !trimmedLine.StartsWith("#"))
        //             {
        //                 string sessionName = trimmedLine.Split('=')[0];
        //                 sessions.Add(sessionName);
        //                 Console.WriteLine($"{index}. {sessionName}");
        //                 index++;
        //             }
        //         }

        //         if (sessions.Count == 0)
        //         {
        //             Console.WriteLine("❌ Сессии не найдены!");
        //             return;
        //         }

        //         Console.WriteLine();
        //         Console.Write("Выберите номер сессии: ");
        //         if (int.TryParse(Console.ReadLine(), out int choice) && choice > 0 && choice <= sessions.Count)
        //         {
        //             string selectedSession = sessions[choice - 1];
        //             File.WriteAllText("active_session.txt", selectedSession);
        //             currentSessionName = selectedSession;

        //             Console.ForegroundColor = ConsoleColor.Green;
        //             Console.WriteLine($"✅ Сессия '{selectedSession}' активирована!");
        //             Console.ResetColor();
        //         }
        //         else
        //         {
        //             Console.WriteLine("❌ Неверный выбор!");
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.ForegroundColor = ConsoleColor.Red;
        //         Console.WriteLine($"❌ Ошибка при смене сессии: {ex.Message}");
        //         Console.ResetColor();
        //     }
        // }

        // static void ShowSessionInfo()
        // {
        //     Console.Clear();
        //     Console.ForegroundColor = ConsoleColor.Magenta;
        //     Console.WriteLine("📱 ИНФОРМАЦИЯ О СЕССИИ");
        //     Console.ResetColor();
        //     Console.WriteLine();

        //     LoadActiveSession();
        //     var (apiId, apiHash, phoneNumber) = GetSessionConfig(currentSessionName);

        //     Console.WriteLine($"Активная сессия: {currentSessionName}");
        //     Console.WriteLine($"API ID: {apiId}");
        //     Console.WriteLine($"API Hash: {apiHash.Substring(0, Math.Min(10, apiHash.Length))}...");
        //     Console.WriteLine($"Телефон: {phoneNumber}");

        //     if (File.Exists($"sessions/{currentSessionName}.session"))
        //     {
        //         Console.ForegroundColor = ConsoleColor.Green;
        //         Console.WriteLine("✅ Файл сессии существует");
        //     }
        //     else
        //     {
        //         Console.ForegroundColor = ConsoleColor.Yellow;
        //         Console.WriteLine("⚠️ Файл сессии не найден (будет создан при первом входе)");
        //     }
        //     Console.ResetColor();
        // }

        // static void ShowMessageInfo()
        // {
        //     Console.Clear();
        //     Console.ForegroundColor = ConsoleColor.Cyan;
        //     Console.WriteLine("📨 ИНФОРМАЦИЯ О СООБЩЕНИИ");
        //     Console.ResetColor();
        //     Console.WriteLine();

        //     try
        //     {
        //         if (File.Exists("message_to_forward.txt"))
        //         {
        //             string messageLink = File.ReadAllText("message_to_forward.txt").Trim();
        //             Console.WriteLine($"Ссылка на сообщение: {messageLink}");
        //         }
        //         else
        //         {
        //             Console.WriteLine("❌ Файл message_to_forward.txt не найден!");
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.ForegroundColor = ConsoleColor.Red;
        //         Console.WriteLine($"❌ Ошибка при чтении файла сообщения: {ex.Message}");
        //         Console.ResetColor();
        //     }
        // }

        // static void ShowChatsList()
        // {
        //     Console.Clear();
        //     Console.ForegroundColor = ConsoleColor.DarkGreen;
        //     Console.WriteLine("👥 СПИСОК ЧАТОВ ДЛЯ РАССЫЛКИ");
        //     Console.ResetColor();
        //     Console.WriteLine();

        //     try
        //     {
        //         if (File.Exists("chats.txt"))
        //         {
        //             string[] chats = File.ReadAllLines("chats.txt");
        //             Console.WriteLine($"Найдено чатов: {chats.Length}");
        //             Console.WriteLine();

        //             for (int i = 0; i < chats.Length; i++)
        //             {
        //                 Console.WriteLine($"{i + 1}. {chats[i]}");
        //             }
        //         }
        //         else
        //         {
        //             Console.WriteLine("❌ Файл chats.txt не найден!");
        //         }
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.ForegroundColor = ConsoleColor.Red;
        //         Console.WriteLine($"❌ Ошибка при чтении списка чатов: {ex.Message}");
        //         Console.ResetColor();
        //     }
        // }

        static void LoadActiveSession()
        {
            try
            {
                if (File.Exists("active_session.txt"))
                {
                    currentSessionName = File.ReadAllText("active_session.txt").Trim();
                }
                else
                {
                    currentSessionName = "default";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Ошибка при загрузке сессии: {ex.Message}");
                currentSessionName = "default";
            }
        }

        static (string apiId, string apiHash, string phoneNumber) GetSessionConfig(string sessionName)
        {
            try
            {
                if (!File.Exists("sessions/sessions.txt"))
                {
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
                        {
                            return (parts[0], parts[1], parts[2]);
                        }
                    }
                }

                return ("", "", "");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка при чтении конфигурации сессии: {ex.Message}");
                return ("", "", "");
            }
        }
    }
}