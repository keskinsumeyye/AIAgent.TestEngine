using AIAgent.TestEngine.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;



namespace AIAgent.TestEngine
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

            string? apiKeyName = config["GeminiConfig:ApiKey"];
            
            string? myApiKey = Environment.GetEnvironmentVariable(apiKeyName ?? "")
                              ?? throw new Exception($"API Key not found in Environment Variables! Checked for: '{apiKeyName}'");

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = false });
            var page = await browser.NewPageAsync();

            var ai = new AIService(myApiKey);
            var parser = new StepParser();
            var executor = new StepExecutor(page);

            Console.WriteLine("=== Autonomous QA Agent Ready for Mission ===");
            Console.WriteLine("You can type 'exit' to log out.");

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\nEnter your target: ");
                string objective = Console.ReadLine() ?? "";
                Console.ResetColor();

                if (string.IsNullOrEmpty(objective) || objective.ToLower() == "exit") break;

                string history = "";
                bool isComplete = false;

                while (!isComplete)
                {
                    try
                    {
                        string html = await page.ContentAsync();

                        string currentContext = string.IsNullOrEmpty(history) ? "No actions taken yet." : history;
                        string aiResponse = await ai.AskAiAsync(objective, html, currentContext);

                        var step = parser.Parse(aiResponse);
                        if (step == null) continue;
                        Console.WriteLine($"[Agent Thought]: {step.Reason}");

                        if (step.Action.ToLower() == "verify")
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine($"[SUCCESS] : {step.Value}");
                            Console.ResetColor();                       
                            break;
                          
                        }
                        else
                        {
                            await executor.ExecuteStepAsync(step);
                            history += $" | Action: {step.Action} on {step.Selector} because {step.Reason}";
                            await Task.Delay(1500);
                        }                      

                      
                    }
                    catch (Exception ex)

                    {
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine($"[ERROR/Self-Healing] : {ex.Message}");
                        Console.ResetColor();

                        history += " | ERROR: The previous selector could not be found, please analyze the page again.";

                        Console.WriteLine("[System Resting...] Waiting 2,5 seconds...");
                        await Task.Delay(2500);
                        // The loop starts over, the AI ​​sees the error in the history and tries a new path.
                    }

                }

            }
            Console.WriteLine("\nThe agent is being shut down. Good luck with your tests!");
        }
    }
}
