using Microsoft.Extensions.AI;
using OllamaSharp;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace OSSChatApp
{

    //https://github.com/ollama/ollama
    internal class OllamaSharpAccessor
    {
        private IChatClient _chatClient;
        private List<ChatMessage> _chatHistory;

        public OllamaSharpAccessor()
        {
            _chatClient = new OllamaApiClient(new Uri("http://localhost:11434/"), "gpt-oss:20b");
            _chatHistory = new List<ChatMessage>();
        }

        public async IAsyncEnumerable<string> ChatWithOllamaAsync(string input)
        {
            StringBuilder builder = new StringBuilder();

            if (!string.IsNullOrEmpty(input))
            {
                _chatHistory.Add(new ChatMessage(ChatRole.User, input));

                await foreach (var update in _chatClient.GetStreamingResponseAsync(_chatHistory))
                {
                    builder.Append(update.Text);
                    yield return update.Text;
                }
                _chatHistory.Add(new ChatMessage(ChatRole.Assistant, builder.ToString()));
            }
        }

    }

   
}
