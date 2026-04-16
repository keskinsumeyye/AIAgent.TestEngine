
namespace AIAgent.TestEngine.Models
{
    public record TestStep
    {
        public string Action { get; init; } = string.Empty;
        public string Selector { get; init; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Reason { get; init; } = string.Empty;
    }
}
