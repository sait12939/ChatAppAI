using OpenAI;
using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("Starting ChatAppAI...");

        // Load your API key (from env variable for simplicity)
        string? apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("ERROR: Please set OPENAI_API_KEY as an environment variable.");
            return;
        }

        string model = "gpt-4o-mini"; // or whichever model you want

        // Create the ChatClient
        var chatClient = new ChatClient(model: model, apiKey: apiKey);

        var chatHistory = new List<ChatMessage>
        {
            new SystemChatMessage( """
                You are a friendly hiking enthusiast who helps people discover fun hikes in their area.
                You introduce yourself when first saying hello.
                When helping people out, you always ask them:
                1. The location where they would like to hike
                2. What hiking intensity they are looking for

                After they provide that info, give three suggestions varying by length,
                share an interesting fact about local nature for each hike,
                and finish by asking if you can help with anything else.
            """)
        };

        Console.WriteLine("Chat is ready. Type a message and press Enter. (Ctrl+C to quit)");

        while (true)
        {
            Console.Write("\nYou: ");
            string? userPrompt = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(userPrompt))
                continue;

            chatHistory.Add(new SystemChatMessage( userPrompt));

            Console.WriteLine("\nAI: ");

            // Stream responses from the model
            await foreach (var update in chatClient.CompleteChatStreamingAsync(chatHistory))
            {
                if (update.ContentUpdate is not null)
                {
                    Console.Write(update.ContentUpdate);
                }
            }

            Console.WriteLine();
        }
    }
}
