using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using MuseumTourManagement.Core.Agent;
using MuseumTourManagement.Core.DataStructures;
using OpenAI;
using System.ClientModel;
using System.Diagnostics;
using System.Globalization;

namespace MuseumTourManagement.Agent
{
    // MuseumAgent connects the AI to our 3 arms in MuseumPlugin
    // Today's date is set when the agent is created, so the form creates a new agent each time it opens
    public class MuseumAgent
    {
        private const int MaxMessages = 10; // keep the system message + the last 10 messages
        private const int MaxQuestionLength = 500; //longer questions cost more and are not needed here
        private readonly Kernel _kernel;
        private readonly IChatCompletionService _chat;
        private readonly ChatHistory _history; // remembers the conversation
        private bool _busy; //true while a question is waiting for gemini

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
            string model = Environment.GetEnvironmentVariable("GEMINI_MODEL") ?? "gemini-3.5-flash-lite";
            builder.AddOpenAIChatCompletion(model, client);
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
                + "tell visitors to use the Book this tour button, or Manage bookings in the main menu to cancel. "
                + "If a function returns nothing, say so. Never invent tours or prices. "
                + "Keep answers short and in plain text, with no ** or other markdown.");
        }
        // 4. Sends the visitor's question and returns the AI's answer
        public async Task<string> AskAsync(string question)
        {
            //check the question before anything is sent to gemini
            string? problem = QuestionProblem(question);
            if (problem != null)
            {
                return problem;
            }

            TrimHistory(); // make room first
            int countBefore = _history.Count; // remember where this question starts
            _history.AddUserMessage(question);

            PromptExecutionSettings settings = new PromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() // the AI decides which arm to use
            };

            _busy = true; //set just before try so finally always clears it
            try
            {
                ChatMessageContent reply = await _chat.GetChatMessageContentAsync(_history, settings, _kernel);
                string answer = reply.Content ?? "";
                if (string.IsNullOrWhiteSpace(answer))
                {
                    //an empty answer kept in the history would make gemini refuse every next question
                    RemoveSince(countBefore);
                    return "Sorry, I could not answer that. Please ask in another way.";
                }
                _history.AddAssistantMessage(answer);
                return answer;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("MuseumAgent: " + ex.Message); //shows the real reason in the visual studio output window
                // remove the question and any arm calls added before the failure
                RemoveSince(countBefore);
                return "Assistant not available right now.";
            }
            finally
            {
                _busy = false;
            }
        }

        //why a question cannot be sent, or null if it can
        private string? QuestionProblem(string question)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return "Please type a question.";
            }
            if (question.Length > MaxQuestionLength)
            {
                return "Please keep the question to " + MaxQuestionLength + " characters or fewer.";
            }
            //two questions at once would mix up the history
            if (_busy)
            {
                return "Please wait for the last answer.";
            }
            return null;
        }

        //removes this question and any arm calls added after it
        private void RemoveSince(int countBefore)
        {
            while (_history.Count > countBefore)
            {
                _history.RemoveAt(_history.Count - 1); //remove one message
            }
        }

        // Removes the oldest messages, always keeping the system message at position 0
        private void TrimHistory()
        {
            while (_history.Count > MaxMessages + 1)
            {
                _history.RemoveAt(1);
            }
            // never start with an arm's result whose question was removed
            while (_history.Count > 1 && _history[1].Role != AuthorRole.User)
            {
                _history.RemoveAt(1);
            }
        }
    }
}