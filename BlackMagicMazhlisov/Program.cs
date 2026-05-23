using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;

namespace BlackMagicMazhlisov
{
    public class UserInfo
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string ContractId { get; set; } = "";
        public string Status { get; set; } = "";
    }

    public class ContractInfo
    {
        public string ContractId { get; set; } = "";
        public string Address { get; set; } = "";
        public DateTime EndDate { get; set; }
    }

    public class VipUserResult
    {
        public string Name { get; set; } = "";
        public string TimeLeft { get; set; } = "";
    }

    class Program
    {
        static void Main()
        {
            string userInfoPath = "UserInfo.json";
            string contractsInfoPath = "ContractsInfo.json";
            string outputPath = "VipUsersOutput.json";

            Console.WriteLine(" Запуск программы BlackMagicMazhlisov ");

            if (!File.Exists(userInfoPath) || !File.Exists(contractsInfoPath))
            {
                Console.WriteLine("Ошибка: Входные JSON-файлы не найдены в папке bin/Debug!");
                return;
            }

            string usersJson = File.ReadAllText(userInfoPath);
            string contractsJson = File.ReadAllText(contractsInfoPath);

            List<UserInfo> users = JsonSerializer.Deserialize<List<UserInfo>>(usersJson) ?? new();
            List<ContractInfo> contracts = JsonSerializer.Deserialize<List<ContractInfo>>(contractsJson) ?? new();

            DateTime now = DateTime.Now;

            var vipReport = users
                .Where(u => u.Status.Equals("VIP", StringComparison.OrdinalIgnoreCase))
                .Join(
                    contracts,
                    user => user.ContractId,
                    contract => contract.ContractId,
                    (user, contract) =>
                    {
                        TimeSpan timeLeft = contract.EndDate - now;
                        string timeLeftString = timeLeft.Days > 0
                            ? $"{timeLeft.Days} дней"
                            : "Срок обслуживания истек";

                        return new VipUserResult
                        {
                            Name = user.Name,
                            TimeLeft = timeLeftString
                        };
                    })
                .ToList();

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            string outputJson = JsonSerializer.Serialize(vipReport, options);

            File.WriteAllText(outputPath, outputJson);

            Console.WriteLine($"\n[BlackMagic]: Анализ успешно завершен!");
            Console.WriteLine($"Результаты сохранены в файл: {outputPath}");
            Console.WriteLine("\nСодержимое выходного файла:");
            Console.WriteLine(outputJson);
        }
    }
}
