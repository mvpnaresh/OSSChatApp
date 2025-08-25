using Microsoft.Extensions.AI;
using System.ComponentModel.DataAnnotations.Schema;

namespace OSSChatApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("GPT-OSS Chat - Type 'exit' to quit");
            Console.WriteLine();

            OllamaSharpAccessor ollamaSharpAccessor = new OllamaSharpAccessor();

            while (true)
            {
                Console.Write("You: ");
                var userInput = Console.ReadLine();

                if (userInput?.ToLower() == "exit")
                    break;

                if (string.IsNullOrWhiteSpace(userInput))
                    continue;

                Console.Write("Assistant: ");

                await foreach (var chunk in ollamaSharpAccessor.ChatWithOllamaAsync(userInput))
                {
                    Console.Write(chunk);
                }

                Console.WriteLine();
                Console.WriteLine();

            }
        }
    }
}
