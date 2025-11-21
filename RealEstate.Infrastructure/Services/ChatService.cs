using Microsoft.Extensions.Options;
using OpenAI.Chat;
using RealEstate.Application.Interfaces;
using RealEstate.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RealEstate.Infrastructure.Services
{
    public class ChatService : IChatService
    {
        private readonly OpenAISettings _settings;
        private readonly ChatClient _chatClient;

        public ChatService(IOptions<OpenAISettings> options, OpenAI.OpenAIClient client)
        {
            _settings = options.Value;

            // Basic validation
            if (string.IsNullOrWhiteSpace(_settings.ApiKey))
            {
                throw new System.ArgumentException("OpenAI ApiKey is not configured.");
            }

            // client is injected now
            _chatClient = client.GetChatClient(_settings.Model);
        }

        public async Task<string> GetResponseAsync(string userMessage)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
            {
                throw new System.ArgumentException("User message cannot be empty.", nameof(userMessage));
            }

            var messages = new List<ChatMessage>
            {
                new SystemChatMessage("You are a helpful assistant for a Real Estate application. You only answer questions related to real estate, property management, buying, selling, renting, and the features of this application. If a user asks about other topics, politely decline and remind them that you can only assist with real estate matters."),
                new UserChatMessage(userMessage)
            };

            var result = await _chatClient.CompleteChatAsync(messages);

            ChatCompletion completion = result.Value;

            if (completion.Content == null || completion.Content.Count == 0)
            {
                 return string.Empty;
            }

            return completion.Content[0].Text;
        }
    }
}
