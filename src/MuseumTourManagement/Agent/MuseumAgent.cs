using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using MuseumTourManagement.Core.Agent;
using MuseumTourManagement.Core.DataStructures;
using OpenAI;
using System.ClientModel;
using System.Globalization;

namespace MuseumTourManagement.Agent
{
    // MuseumAgent connects the AI to our 3 arms in MuseumPlugin
    public class MuseumAgent
    {
        private readonly Kernel _kernel;
        private readonly IChatCompletionService _chat;
        private readonly ChatHistory _history; // remembers the conversation

        public MuseumAgent(TourManager tourManager, Func<DateTime> getNow)
        {
            // 1. Connect to the AI provider
            IKernelBuilder builder = Kernel.CreateBuilder();
            string? key = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new InvalidOperationException("Assistant not available");
            }
            OpenAIClient client = new OpenAIClient(
                new ApiKeyCredential(key),
                new OpenAIClientOptions { Endpoint = new Uri("https://generativelanguage.googleapis.com/v1beta/openai/") });
            builder.AddOpenAIChatCompletion("gemini-2.5-flash", client);
            _kernel = builder.Build();


            // 2. Give the AI its arms
            _kernel.Plugins.AddFromObject(new MuseumPlugin(tourManager, getNow), "Museum");
            _chat = _kernel.GetRequiredService<IChatCompletionService>();

            // 3. Tell the AI its job and today's date
            _history = new ChatHistory();
            _history.AddSystemMessage(
                "You are the Da Vinci Museum tour assistant. Today is "
                + getNow().ToString("dddd yyyy-MM-dd", CultureInfo.InvariantCulture) + ". "
                + "Answer only using the museum functions. You cannot book or cancel; "
                + "tell visitors to use the booking form for that. Keep answers short.");
        }

        // 4. Sends the visitor's question and returns the AI's answer
        public async Task<string> AskAsync(string question)
        {
            _history.AddUserMessage(question);
            PromptExecutionSettings settings = new PromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() // the AI decides which arm to use
            };

            ChatMessageContent reply = await _chat.GetChatMessageContentAsync(_history, settings, _kernel);
            string answer = reply.Content ?? "";
            _history.AddAssistantMessage(answer);
            return answer;
        }
    }
}