using System;
using TDEFactorySolid.Factories;

namespace TDEFactorySolid
{
    class Program
    {
        static void Main(string[] args)
        {
            NotificationFactory? factory = null;

            Console.WriteLine("=== Sistema de Geração de Notificações ===");
            Console.WriteLine("Escolha o tipo de notificação:");
            Console.WriteLine("1 - E-mail");
            Console.WriteLine("2 - SMS");
            Console.WriteLine("3 - Push");
            Console.Write("Opção: ");

            string? option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    factory = new EmailNotificationFactory();
                    break;
                case "2":
                    factory = new SmsNotificationFactory();
                    break;
                case "3":
                    factory = new PushNotificationFactory();
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    return;
            }

            Console.Write("Digite a mensagem: ");
            string? message = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(message))
            {
                Console.WriteLine("Mensagem inválida.");
                return;
            }

            factory.Notify(message);

            Console.WriteLine("Processo concluído com sucesso.");
        }
    }
}
