

using AIAgent.TestEngine.Models;
using System.Text.Json;

namespace AIAgent.TestEngine.Services
{
    public class StepParser
    {
        public TestStep? Parse(string rawContent)
        {
            try
            {
                var cleanJson = rawContent.Replace("```json", "").Replace("```", "").Trim();
                return JsonSerializer.Deserialize<TestStep>(cleanJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch {
                Console.WriteLine("[Parser]: The JSON format was corrupted.");
                return null;
            }
        }
    }
}
